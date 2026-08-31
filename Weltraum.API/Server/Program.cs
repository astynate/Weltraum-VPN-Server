using Weltraum.Core;
using Weltraum.Core.Dependencies.Repositories.Account;
using Weltraum.Core.Models.Account;
using Weltraum.Dependencies.Services;
using Weltraum.Repositories.Account;
using Weltraum.Repositories.Repositories;
using Weltraum.Services.External.FileService;
using Weltraum.Services.Internal.Handlers;
using Weltraum.Services.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Weltraum.Core.Dependencies.Services.Internal.Services;
using Weltraum.Core.Dependencies.Services.Internal.Helpers;
using Weltraum.Repositories.Contexts;
using Weltraum.Services.Internal.Services;
using Weltraum.Services;
using Weltraum.Core.Dependencies.Services.Internal.Handlers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        builder => builder
        .SetIsOriginAllowed(origin => true)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials());
});

builder.Services.AddTransient<LoggingMiddleware>();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<GlobalContext>();

builder.Services.AddScoped<IAccountsRepository, AccountsRepository>();
builder.Services.AddScoped<ISessionsRepository, SessionsRepository>();
builder.Services.AddScoped<IConfirmationsRepository, ConfirmationsRespository>();
builder.Services.AddScoped<IRequestHandler, RequestHandler>();

builder.Services.AddSingleton<IValidationService, ValidationService>();
builder.Services.AddSingleton<ITokenService, JwtService>();
builder.Services.AddSingleton<IEncryptionService, EncryptionService>();
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddSingleton<ISerializationHelper, SerializationHelper>();
builder.Services.AddSingleton<IUserAgentHandler, UserAgentHandler>();
builder.Services.AddSingleton<IFileService, FileService>();
builder.Services.AddSingleton<IImageService, ImageService>();

builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = Configuration.Issuer,
            ValidAudience = Configuration.Audience,
            LifetimeValidator = (before, expires, token, param) => expires > DateTime.UtcNow,
            IssuerSigningKey = Configuration.GetSecurityKey(),
        };
    });


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseMiddleware<LoggingMiddleware>();

app.Use(async (context, next) =>
{
    var accessToken = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    var refreshToken = context.Request.Cookies["system_refresh_token"];

    ITokenService tokenService = context.RequestServices.GetRequiredService<ITokenService>();

    var isTokensEmpthy = string.IsNullOrEmpty(accessToken) == false && string.IsNullOrEmpty(refreshToken) == false;
    var isTokensValid = tokenService.IsTokenValid(accessToken) == true && tokenService.IsTokenAlive(accessToken) == false;

    if (isTokensEmpthy && isTokensValid)
    {
        var sessionsRepository = context.RequestServices.GetRequiredService<ISessionsRepository>();
        var userId = tokenService.GetUserIdFromToken(accessToken);

        if (tokenService.IsTokenValid(accessToken) && string.IsNullOrEmpty(userId) == false)
        {
            AccountSession? sessionModel = await sessionsRepository
                .GetSessionByTokenAndUserId(Guid.Parse(userId), refreshToken ?? "");

            if (sessionModel != null && sessionModel.EndTime >= DateTime.Now)
            {
                accessToken = tokenService.GenerateAccessToken(userId, Configuration.accessTokenLifeTimeInMinutes,
                    Configuration.TestEncryptionKey);

                context.Request.Headers["Authorization"] = "Bearer " + accessToken;
                context.Response.Headers["Refresh"] = accessToken;
            }
        }
    }

    await next(context);
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("CorsPolicy");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

app.MapFallbackToFile("index.html");

app.UseAuthentication();
app.UseAuthorization();

app.Run();