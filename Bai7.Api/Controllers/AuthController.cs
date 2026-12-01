using Bai7.Api.Contracts;
using Bai7.Api.Data;
using Bai7.Api.Models;
using Bai7.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Bai7.Api.Controllers;

[ApiController]
[Route("auth")]
public sealed class AuthController(
    AppDbContext database,
    IPasswordHasher<UserAccount> passwordHasher,
    JwtTokenService tokenService) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim();
        if (await database.UserAccounts.AnyAsync(user => user.Username == username, cancellationToken))
        {
            return Conflict(new { detail = "Tên đăng nhập đã được sử dụng." });
        }

        var user = new UserAccount
        {
            Username = username,
            FullName = request.FullName.Trim(),
            Email = email,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        database.UserAccounts.Add(user);

        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            return Conflict(new { detail = "Tên đăng nhập đã được sử dụng." });
        }

        return CreatedAtAction(nameof(Register), new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        });
    }

    [HttpPost("token")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<AccessTokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AccessTokenResponse>> Login(
        [FromForm] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var username = request.Username.Trim();
        var user = await database.UserAccounts.SingleOrDefaultAsync(
            account => account.Username == username,
            cancellationToken);
        if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
            == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { detail = "Tên đăng nhập hoặc mật khẩu không chính xác." });
        }

        var (token, expiresAt) = tokenService.CreateToken(user);
        return Ok(new AccessTokenResponse { AccessToken = token, ExpiresAt = expiresAt });
    }
}
