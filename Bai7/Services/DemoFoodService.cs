using Bai7.Models;

namespace Bai7.Services;

public sealed class DemoFoodService : IFoodService
{
    private readonly List<FoodItem> _foods =
    [
        new() { Id = 1, Name = "Phở bò", Description = "Phở bò nóng với rau thơm.", Price = 55000, Address = "Quận 1", ContributorName = "Linh" },
        new() { Id = 2, Name = "Cơm tấm", Description = "Sườn nướng, bì, chả và trứng.", Price = 45000, Address = "Quận 3", ContributorName = "Minh" },
        new() { Id = 3, Name = "Bún bò Huế", Description = "Vị cay nhẹ, nước dùng đậm đà.", Price = 50000, Address = "Quận 10", ContributorName = "An" },
        new() { Id = 4, Name = "Gỏi cuốn", Description = "Cuốn tôm thịt ăn cùng nước chấm.", Price = 35000, Address = "Quận Bình Thạnh", ContributorName = "Hà" },
        new() { Id = 5, Name = "Bánh mì", Description = "Bánh mì giòn, nhân đầy đủ.", Price = 25000, Address = "Quận Phú Nhuận", ContributorName = "Nam" },
        new() { Id = 6, Name = "Bún thịt nướng", Description = "Bún, thịt nướng, rau và đậu phộng.", Price = 40000, Address = "Quận 5", ContributorName = "Linh" },
        new() { Id = 7, Name = "Mì Quảng", Description = "Mì Quảng với tôm và thịt.", Price = 50000, Address = "Quận 7", ContributorName = "Minh" },
        new() { Id = 8, Name = "Bánh xèo", Description = "Bánh xèo giòn ăn kèm rau sống.", Price = 60000, Address = "Quận 3", ContributorName = "An" },
        new() { Id = 9, Name = "Hủ tiếu", Description = "Hủ tiếu nước với thịt và tôm.", Price = 45000, Address = "Quận 11", ContributorName = "Hà" },
        new() { Id = 10, Name = "Cháo gà", Description = "Cháo gà nóng, hành tiêu thơm.", Price = 40000, Address = "Quận Tân Bình", ContributorName = "Nam" },
        new() { Id = 11, Name = "Bánh cuốn", Description = "Bánh cuốn nóng với chả lụa.", Price = 35000, Address = "Quận 1", ContributorName = "Linh" },
        new() { Id = 12, Name = "Cơm gà", Description = "Cơm gà xé với nước mắm gừng.", Price = 50000, Address = "Quận 10", ContributorName = "Demo" },
        new() { Id = 13, Name = "Bún riêu", Description = "Bún riêu cua với rau sống.", Price = 45000, Address = "Quận 4", ContributorName = "Demo" },
        new() { Id = 14, Name = "Bánh canh", Description = "Bánh canh cua sánh nóng.", Price = 55000, Address = "Quận 8", ContributorName = "Demo" }
    ];

    private readonly string _contributorName;
    private int _nextId = 15;

    public DemoFoodService(string contributorName = "Demo")
    {
        _contributorName = contributorName;
    }

    public Task<PageResult<FoodItem>> GetCommunityFoodsAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(GetPage(_foods, page, pageSize, cancellationToken));
    }

    public Task<PageResult<FoodItem>> GetMyFoodsAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var foods = _foods
            .Where(food => StringComparer.Ordinal.Equals(food.ContributorName, _contributorName))
            .ToList();
        return Task.FromResult(GetPage(foods, page, pageSize, cancellationToken));
    }

    public Task<FoodItem> AddFoodAsync(FoodItem food, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(food);
        if (string.IsNullOrWhiteSpace(food.Name))
        {
            throw new ArgumentException("Tên món ăn không được để trống.", nameof(food));
        }

        if (food.Price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(food), "Giá món ăn không được âm.");
        }

        var addedFood = new FoodItem
        {
            Id = _nextId++,
            Name = food.Name.Trim(),
            Description = food.Description.Trim(),
            Price = food.Price,
            Address = food.Address.Trim(),
            ImageUrl = food.ImageUrl.Trim(),
            ContributorName = _contributorName
        };
        _foods.Add(addedFood);
        return Task.FromResult(addedFood);
    }

    public Task DeleteFoodAsync(int foodId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var food = _foods.FirstOrDefault(item =>
            item.Id == foodId && StringComparer.Ordinal.Equals(item.ContributorName, _contributorName));
        if (food is null)
        {
            throw new InvalidOperationException("Không tìm thấy món ăn cá nhân cần xóa.");
        }

        _foods.Remove(food);
        return Task.CompletedTask;
    }

    public Task<FoodItem?> GetRandomCommunityFoodAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_foods.Count == 0 ? null : _foods[Random.Shared.Next(_foods.Count)]);
    }

    public Task<FoodItem?> GetRandomMyFoodAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var foods = _foods.Where(food => StringComparer.Ordinal.Equals(food.ContributorName, _contributorName)).ToList();
        return Task.FromResult(foods.Count == 0 ? null : foods[Random.Shared.Next(foods.Count)]);
    }

    private static PageResult<FoodItem> GetPage(
        IReadOnlyList<FoodItem> foods,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Trang bắt đầu từ 1.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Kích thước trang phải lớn hơn 0.");
        }

        var totalPages = Math.Max(1, (int)Math.Ceiling((double)foods.Count / pageSize));
        var validPage = Math.Min(page, totalPages);
        var items = foods.Skip((validPage - 1) * pageSize).Take(pageSize).ToList();
        return new PageResult<FoodItem>(items, validPage, pageSize, foods.Count);
    }
}
