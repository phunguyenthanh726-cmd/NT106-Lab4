using System.ComponentModel.DataAnnotations;

namespace Bai7.Api.Contracts;

public sealed class CreateFoodRequest
{
    [Required, StringLength(120, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000000")]
    public decimal Price { get; set; }

    [StringLength(300)]
    public string Address { get; set; } = string.Empty;

    [StringLength(2048)]
    public string ImageUrl { get; set; } = string.Empty;
}

public sealed class FoodResponse
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Address { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
    public string ContributorName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}

public sealed class PageResponse<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
}
