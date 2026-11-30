using Bai7.Models;

namespace Bai7.Services;

public interface IFoodService
{
    Task<PageResult<FoodItem>> GetCommunityFoodsAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<PageResult<FoodItem>> GetMyFoodsAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<FoodItem> AddFoodAsync(FoodItem food, CancellationToken cancellationToken = default);

    Task DeleteFoodAsync(int foodId, CancellationToken cancellationToken = default);

    Task<FoodItem?> GetRandomCommunityFoodAsync(CancellationToken cancellationToken = default);

    Task<FoodItem?> GetRandomMyFoodAsync(CancellationToken cancellationToken = default);
}
