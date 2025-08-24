using FacilityLeasing.Repositories.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace FacilityLeasing.Handlers;

public class BasicAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> _options,
    ILoggerFactory _logger,
    UrlEncoder _encoder,
    ITokenRepository _tokenRepository
        ) : AuthenticationHandler<AuthenticationSchemeOptions>(_options, _logger, _encoder)

{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization"))
            return AuthenticateResult.Fail("Unauthorized");

        string token = Request.Headers.Authorization!;

        if (string.IsNullOrEmpty(token))
            return AuthenticateResult.Fail("Unauthorized");

        var tokenFromDb = await _tokenRepository.GetAll().FirstAsync();

        if (token != tokenFromDb.Content)
            return AuthenticateResult.Fail("Unauthorized");

        var claims = new[] { new Claim(ClaimTypes.Name, "ApiUser") };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);

        return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
    }
}
