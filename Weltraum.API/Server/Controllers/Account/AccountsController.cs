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