using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Bai7.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace Bai7.Api.Services;

public sealed class JwtTokenService
{
    private readonly SigningCredentials _credentials;
    private readonly string _issuer;
    private readonly string _audience;

    public JwtTokenService(byte[] signingKey, string issuer, string audience)
    {
        _credentials = new SigningCredentials(new SymmetricSecurityKey(signingKey), SecurityAlgorithms.HmacSha256);
        _issuer = issuer;
        _audience = audience;
    }

    public (string Token, DateTime ExpiresAt) CreateToken(UserAccount user)
    {
        var expiresAt = DateTime.UtcNow.AddHours(1);
        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username)
            ],
            notBefore: DateTime.UtcNow,
            expires: expiresAt,
            signingCredentials: _credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
