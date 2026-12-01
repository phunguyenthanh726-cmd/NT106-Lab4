using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using Bai7.Api.Contracts;
using Bai7.Api.Data;
using Bai7.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bai7.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/foods")]
public sealed class FoodsController(AppDbContext database) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PageResponse<FoodResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageResponse<FoodResponse>>> GetCommunityFoods(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        return Ok(await GetPageAsync(database.Foods, page, pageSize, cancellationToken));
    }

    [HttpGet("me")]
    [ProducesResponseType<PageResponse<FoodResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageResponse<FoodResponse>>> GetMyFoods(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(new { detail = "Token không chứa định danh người dùng hợp lệ." });
        }

        return Ok(await GetPageAsync(
            database.Foods.Where(food => food.UserId == userId),
            page,
            pageSize,
            cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType<FoodResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FoodResponse>> AddFood(
        [FromBody] CreateFoodRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(new { detail = "Token không chứa định danh người dùng hợp lệ." });
        }

        var imageUrl = request.ImageUrl?.Trim() ?? string.Empty;
        if (imageUrl.Length > 0
            && (!Uri.TryCreate(imageUrl, UriKind.Absolute, out var imageUri)
                || (imageUri.Scheme != Uri.UriSchemeHttp && imageUri.Scheme != Uri.UriSchemeHttps)))
        {
            return BadRequest(new { detail = "Đường dẫn ảnh phải dùng HTTP hoặc HTTPS." });
        }

        var food = new Food
        {
            UserId = userId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Price = request.Price,
            Address = request.Address?.Trim() ?? string.Empty,
            ImageUrl = imageUrl,
            CreatedAt = DateTime.UtcNow
        };
        database.Foods.Add(food);
        await database.SaveChangesAsync(cancellationToken);

        var response = await ToFoodResponseQuery(database.Foods.Where(item => item.Id == food.Id))
            .SingleAsync(cancellationToken);
        return CreatedAtAction(nameof(GetMyFoods), new { page = 1, pageSize = 10 }, response);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteFood(int id, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(new { detail = "Token không chứa định danh người dùng hợp lệ." });
        }

        var food = await database.Foods.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (food is null)
        {
            return NotFound(new { detail = "Không tìm thấy món ăn." });
        }

        if (food.UserId != userId)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { detail = "Bạn không có quyền xóa món ăn này." });
        }

        database.Foods.Remove(food);
        await database.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("random")]
    [ProducesResponseType<FoodResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FoodResponse>> GetRandomCommunityFood(CancellationToken cancellationToken)
    {
        var food = await ToFoodResponseQuery(database.Foods)
            .OrderBy(_ => EF.Functions.Random())
            .FirstOrDefaultAsync(cancellationToken);
        return food is null
            ? NotFound(new { detail = "Chưa có món ăn trong cộng đồng." })
            : Ok(food);
    }

    [HttpGet("me/random")]
    [ProducesResponseType<FoodResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FoodResponse>> GetRandomMyFood(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(new { detail = "Token không chứa định danh người dùng hợp lệ." });
        }

        var food = await ToFoodResponseQuery(database.Foods.Where(item => item.UserId == userId))
            .OrderBy(_ => EF.Functions.Random())
            .FirstOrDefaultAsync(cancellationToken);
        return food is null
            ? NotFound(new { detail = "Bạn chưa đóng góp món ăn nào." })
            : Ok(food);
    }

    private async Task<PageResponse<FoodResponse>> GetPageAsync(
        IQueryable<Food> foods,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var totalCount = await foods.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        var validPage = Math.Min(page, totalPages);
        var items = await ToFoodResponseQuery(foods)
            .OrderBy(food => food.CreatedAt)
            .ThenBy(food => food.Id)
            .Skip((validPage - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PageResponse<FoodResponse>
        {
            Items = items,
            Page = validPage,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    private static IQueryable<FoodResponse> ToFoodResponseQuery(IQueryable<Food> foods)
    {
        return foods.Select(food => new FoodResponse
        {
            Id = food.Id,
            UserId = food.UserId,
            Name = food.Name,
            Description = food.Description,
            Price = food.Price,
            Address = food.Address,
            ImageUrl = food.ImageUrl,
            ContributorName = food.User.FullName,
            CreatedAt = food.CreatedAt
        });
    }

    private bool TryGetCurrentUserId(out int userId)
    {
        return int.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out userId);
    }
}
