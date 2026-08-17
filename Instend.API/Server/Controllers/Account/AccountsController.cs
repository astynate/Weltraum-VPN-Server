using Instend.Core;
using Instend.Core.Dependencies.Repositories.Account;
using Instend.Core.TransferModels.Account;
using Instend_Version_2._0._0.Server.TransferModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Instend.Core.Dependencies.Services.Internal.Services;
using Instend.Dependencies.Services;
using Instend.Repositories.Contexts;
using Instend.Core.Dependencies.Services.Internal.Helpers;
using Weltraum.Core.Dependencies.Services.Internal.Handlers;

namespace Instend_Version_2._0._0.Server.Controllers.Account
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

        private readonly GlobalContext _context;

        public AccountsController
        (
            IConfirmationsRepository confirmationsRepository,
            IAccountsRepository accountsRepository,
            IEmailService emailService,
            IEncryptionService encryptionService,
            IRequestHandler requestHandler,
            ISerializationHelper serializationHelper,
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

        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] UserTransferModel user)
        {
            return await _context.Database.CreateExecutionStrategy().ExecuteAsync(async Task<IActionResult> () =>
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    var account = Instend.Core.Models.Account.Account.Create
                    (
                        user.name,
                        user.surname,
                        user.nickname,
                        user.email,
                        user.password,
                        user.dateOfBirth
                    );

                    if (account.IsFailure)
                        return BadRequest(account.Error);

                    await _accountsRepository.AddAsync(account.Value);

                    var confirmation = Instend.Core.Models.Email.AccountConfirmation.Create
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