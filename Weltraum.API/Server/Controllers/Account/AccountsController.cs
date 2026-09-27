using Weltraum.Core;
using Weltraum.Core.Dependencies.Repositories.Account;
using Weltraum.Core.TransferModels.Account;
using Weltraum.Server.TransferModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Weltraum.Core.Dependencies.Services.Internal.Services;
using Weltraum.Dependencies.Services;
using Weltraum.Repositories.Contexts;
using Weltraum.Core.Dependencies.Services.Internal.Helpers;
using Weltraum.Core.Dependencies.Services.Internal.Handlers;
using Microsoft.IdentityModel.Tokens;
using Weltraum.Repositories.Repositories;
using Weltraum.Services.External;
using CSharpFunctionalExtensions;
using CSharpFunctionalExtensions.ValueTasks;

namespace Weltraum.Server.Controllers.Account
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly IConfirmationsRepository _confirmationRepository;

        private readonly IAccountsRepository _accountsRepository;

        private readonly IEmailService _emailService;

        private readonly IEncryptionService _encryptionService;

        private readonly IRequestHandler _requestHandler;

        private readonly ISerializationHelper _serializationHelper;

        private readonly GoogleAuthentificationService _googleAuthentificationSerice;

        private readonly AuthenticationController _authentificationController;

        private readonly GlobalContext _context;

        public AccountsController
        (
            IConfirmationsRepository confirmationsRepository,
            IAccountsRepository accountsRepository,
            ISessionsRepository sessionsRepository,
            IEmailService emailService,
            IEncryptionService encryptionService,
            IRequestHandler requestHandler,
            ISerializationHelper serializationHelper,
            ITokenService tokenService,
            GoogleAuthentificationService googleAuthentificationSerice,
            GlobalContext context
        )
        {
            _confirmationRepository = confirmationsRepository;
            _encryptionService = encryptionService;
            _accountsRepository = accountsRepository;
            _serializationHelper = serializationHelper;
            _emailService = emailService;
            _requestHandler = requestHandler;
            _context = context;
            _googleAuthentificationSerice = googleAuthentificationSerice;

            _authentificationController = new AuthenticationController
            (
                tokenService,
                accountsRepository,
                confirmationsRepository,
                emailService,
                encryptionService,
                sessionsRepository,
                serializationHelper
            );
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAccount(Guid? id)
        {
            var userId = _requestHandler
                .GetUserId(HttpContext.Request.Headers["Authorization"].FirstOrDefault());

            if (userId.IsFailure)
                return Unauthorized("Invalid token");

            var accountId = id.HasValue ? id.Value : Guid.Parse(userId.Value);
            var account = await _accountsRepository.GetByIdAsync(accountId);

            if (account == null)
                return Unauthorized("User not found");

            return Ok(_serializationHelper.SerializeWithCamelCase(account));
        }

        [HttpGet]
        [Route("/api/accounts/email")]
        public async Task<IActionResult> GetAccountByEmail(string email)
        {
            var account = await _accountsRepository.GetByEmailAsync(email);

            if (account == null)
                return BadRequest("User not found");

            return Ok(_serializationHelper.SerializeWithCamelCase(account));
        }

        /// <summary>
        /// TO DO
        /// PASSWORD EMTHY TOKEN SECURITY
        /// !!! JSON IGNORE !!!
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromForm] UserTransferModel user)
        {
            return await _context.Database.CreateExecutionStrategy().ExecuteAsync(async Task<IActionResult> () =>
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    var account = Core.Models.Account.Account.Create
                    (
                        user.fullname,
                        user.email,
                        user.password,
                        user.avatarPath
                    );

                    if (account.IsFailure)
                        return BadRequest(account.Error);

                    await _accountsRepository.AddAsync(account.Value);

                    if (user.password.IsNullOrEmpty())
                    {
                        await transaction.CommitAsync();

                        var result = await _authentificationController
                            .LoginWithAccountAsync(account.Value, "Device");

                        var resultObject = new 
                        { 
                            account = account.Value, 
                            result.Value.accessToken, 
                            result.Value.refreshToken 
                        };

                        if (result.IsSuccess)
                            return Ok(_serializationHelper.SerializeWithCamelCase(resultObject));

                        return Unauthorized(result.Error);
                    }

                    var confirmation = Core.Models.Email.AccountConfirmation.Create
                    (
                        account.Value.Email,
                        _encryptionService.GenerateSecretCode(6),
                        account.Value.Id
                    );

                    if (confirmation.IsFailure)
                        return BadRequest(confirmation.Error);

                    await _confirmationRepository.AddAsync(confirmation.Value);

                    var email = account.Value.Email;
                    var code = confirmation.Value.Code;
                    var link = "account/email/confirmations/" + confirmation.Value.Link;

                    await _emailService.SendEmailConfirmation(email, code, Configuration.URL + link);

                    await transaction.CommitAsync();

                    return Ok(confirmation.Value.Link);
                }
            });
        }

        [HttpPost("external")]
        public async Task<IActionResult> AuthorizeExternal([FromBody] ExternalAuthorizationModel model)
        {
            return await _context.Database.CreateExecutionStrategy().ExecuteAsync(async Task<IActionResult> () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();

                var externalResult = await _googleAuthentificationSerice.GetUserDataByID(model.Token);

                if (externalResult.IsFailure)
                    return Unauthorized(externalResult.Error);

                var externalUser = externalResult.Value;

                if (externalUser.Email.IsNullOrEmpty() || externalUser.FullName.IsNullOrEmpty())
                    return BadRequest("Invalid token");

                var account = await _accountsRepository.GetByEmailAsync(externalUser.Email ?? "");
                    
                Result<Core.Models.Account.Account> newAccount = Result.Failure<Core.Models.Account.Account>("Account is null");

                if (account == null)
                {
                    newAccount = Core.Models.Account.Account.Create
                    (
                        externalUser.FullName ?? "",
                        externalUser.Email ?? "",
                        _encryptionService.GenerateSecretCode(12),
                        externalUser.AvatarUrl
                    );

                    if (newAccount.IsFailure)
                        return BadRequest(newAccount.Error);

                    await _accountsRepository.AddAsync(newAccount.Value);

                    var confirmation = Core.Models.Email.AccountConfirmation.Create
                    (
                        newAccount.Value.Email,
                        _encryptionService.GenerateSecretCode(6),
                        newAccount.Value.Id
                    );

                    if (confirmation.IsFailure)
                        return BadRequest(confirmation.Error);

                    await _confirmationRepository.AddAsync(confirmation.Value);

                    var email = newAccount.Value.Email;
                    var code = confirmation.Value.Code;
                    var link = "account/email/confirmations/" + confirmation.Value.Link;

                    await _emailService.SendEmailConfirmation(email, code, Configuration.URL + link);

                    await transaction.CommitAsync();
                }

                var finalAccount = account ?? newAccount.Value;

                var result = await _authentificationController
                    .LoginWithAccountAsync(finalAccount, "Device");

                var resultObject = new
                {
                    account = finalAccount,
                    result.Value.accessToken,
                    result.Value.refreshToken
                };

                if (result.IsSuccess)
                    return Ok(_serializationHelper.SerializeWithCamelCase(resultObject));

                return BadRequest();
            });
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> Update([FromForm] UpdateAccountTranferModel accountTransferModel)
        {
            var userId = _requestHandler
                .GetUserId(HttpContext.Request.Headers["Authorization"].FirstOrDefault());

            if (userId.IsFailure)
                return Unauthorized("Invalid token");

            var account = await _accountsRepository
                .GetByIdAsync(Guid.Parse(userId.Value));

            if (account == null)
                return Conflict("Account not found");

            await _accountsRepository.Update
            (
                Guid.Parse(userId.Value),
                account,
                accountTransferModel
            );

            if (accountTransferModel.avatar != null && accountTransferModel.avatar.Length > 0)
            {
                var avatarAsBytes = Convert
                    .FromBase64String(accountTransferModel.avatar);

                await System.IO.File
                    .WriteAllBytesAsync(account.Avatar, avatarAsBytes);
            }

            return Ok();
        }
    }
}