using Weltraum.Core.Dependencies.Repositories.Account;
using Weltraum.Core.Dependencies.Services.Internal.Services;
using Weltraum.Dependencies.Services;
using Weltraum.Repositories.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Weltraum.Server.Controllers.Account
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfirmationsController : ControllerBase
    {
        private readonly IAccountsRepository _accountsRepository;

        private readonly IConfirmationsRepository _confirmationRespository;

        private readonly GlobalContext _context;

        public ConfirmationsController
        (
            GlobalContext context, 
            IAccountsRepository accountsRepository, 
            IConfirmationsRepository confirmationRespository
        )
        {
            _context = context;
            _accountsRepository = accountsRepository;
            _confirmationRespository = confirmationRespository;
        }

        [HttpGet("link/{link}")]
        public async Task<IActionResult> GetConfirmationByLink(Guid link)
        {
            var confirmation = await _confirmationRespository.GetByLinkAsync(link);

            if (confirmation.IsFailure)
                return BadRequest(confirmation.Error);

            return Ok(confirmation.Value.Email);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmEmailAddress([FromForm] Guid link, [FromForm] string code)
        {
            var confirmation = await _confirmationRespository.GetByLinkAsync(link);

            if (confirmation.IsFailure)
                return BadRequest(confirmation.Error);

            if (confirmation.Value.Code.ToLower() != code.ToLower())
                return BadRequest("Incorrect code");

            await _context.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    await _confirmationRespository.DeleteAsync(confirmation.Value);
                    await _accountsRepository.Confirm(confirmation.Value.Email);

                    transaction.Commit();
                }
            });

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> ResendConfirmation(IEmailService emailService, IEncryptionService encryptionService, string link)
        {
            if (string.IsNullOrEmpty(link))
                return BadRequest("Invalid link");

            var confirmationUpdateResult = await _confirmationRespository
                .UpdateByLinkAsync(encryptionService, link);

            if (confirmationUpdateResult.IsFailure)
                return Conflict(confirmationUpdateResult.Error);

            await emailService.SendEmailConfirmation
            (
                confirmationUpdateResult.Value.Email, 
                confirmationUpdateResult.Value.Code,
                confirmationUpdateResult.Value.Link.ToString()
            );

            return Ok();
        }
    }
}