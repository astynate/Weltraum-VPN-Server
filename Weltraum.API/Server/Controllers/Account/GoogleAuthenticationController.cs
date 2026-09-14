using Weltraum.Core;
using Weltraum.Core.Dependencies.Repositories.Account;
using Weltraum.Core.Dependencies.Services.Internal.Services;
using Weltraum.Core.Models.Account;
using Weltraum.Core.Models.Email;
using Weltraum.Dependencies.Services;
using Weltraum.Repositories.Repositories;
using Microsoft.AspNetCore.Mvc;
using DocumentFormat.OpenXml.Spreadsheet;
using Google.Apis.Auth;
using Org.BouncyCastle.Asn1.Ocsp;
using Weltraum.Services.Internal.Services;

namespace Weltraum._0._0.Server.Controllers.Account
{
    [ApiController]
    [Route("api/[controller]")]
    public class GoogleAuthenticationController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        private readonly IAccountsRepository _accountsRepository;

        private readonly IConfirmationsRepository _confirmationRepository;

        private readonly ISessionsRepository _sessionsRepository;

        private readonly IEncryptionService _encryptionService;

        private readonly IEmailService _emailService;

        public GoogleAuthenticationController
        (
            ITokenService tokenService,
            IAccountsRepository usersRepository,
            IConfirmationsRepository emailRepository,
            IEmailService emailService,
            IEncryptionService encryptionService,
            ISessionsRepository sessionsRepository
        )
        {
            _tokenService = tokenService;
            _accountsRepository = usersRepository;
            _confirmationRepository = emailRepository;
            _sessionsRepository = sessionsRepository;
            _encryptionService = encryptionService;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromForm] string email, [FromForm] string password)
        {
            return Ok();
            //var payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken);

            // payload.Email
            // payload.Name
            // payload.Picture
            // payload.Subject (Google user ID)

            // 1. Check if user exists in your DB
            //var user = await _db.Users.FirstOrDefaultAsync(u => u.GoogleId == payload.Subject);

            //if (user == null)
            //{
            //    user = new User
            //    {
            //        GoogleId = payload.Subject,
            //        Email = payload.Email,
            //        Name = payload.Name,
            //        PhotoUrl = payload.Picture
            //    };

            //    _db.Users.Add(user);
            //    await _db.SaveChangesAsync();
            //}

































            //string accessToken = _tokenService
            //    .GenerateAccessToken(account.Id.ToString(), 30, Configuration.TestEncryptionKey);

            //string refreshToken = _tokenService
            //    .GenerateRefreshToken(account.Id.ToString());

            //var sessionCreationResult = AccountSession.Create
            //(
            //    "",
            //    "",
            //    refreshToken,
            //    account.Id
            //);

            //if (sessionCreationResult.IsFailure)
            //    return BadRequest(sessionCreationResult.Error);

            //await _sessionsRepository.AddSessionAsync(sessionCreationResult.Value);
            //await _emailService.SendLoginNotificationEmail(account.Email, sessionCreationResult.Value);

            //Response.Cookies.Append("system_refresh_token", refreshToken, new CookieOptions
            //{
            //    HttpOnly = true,
            //    Secure = true,
            //    MaxAge = TimeSpan.FromDays(Configuration.refreshTokenLifeTimeInDays)
            //});

            //return Ok(accessToken);
        }
    }
}