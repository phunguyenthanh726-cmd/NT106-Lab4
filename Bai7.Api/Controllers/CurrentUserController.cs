using System.IdentityModel.Tokens.Jwt;
using Bai7.Api.Contracts;
using Bai7.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bai7.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/user")]
public sealed class CurrentUserController(AppDbContext database) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserResponse>> GetCurrentUser(CancellationToken cancellationToken)
    {
        var subject = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!int.TryParse(subject, out var userId))
        {
            return Unauthorized(new { detail = "Token không chứa định danh người dùng hợp lệ." });
        }

        var user = await database.UserAccounts
            .Where(account => account.Id == userId)
            .Select(account => new UserResponse
            {
                Id = account.Id,
                Username = account.Username,
                FullName = account.FullName,
                Email = account.Email,
                CreatedAt = account.CreatedAt
            })
            .SingleOrDefaultAsync(cancellationToken);

        return user is null ? Unauthorized() : Ok(user);
    }
}
