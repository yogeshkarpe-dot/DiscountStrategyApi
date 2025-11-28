using DiscountStrategyApi.Services.Interfaces;

namespace DiscountStrategyApi.Services;

public class OrderService : IOrderService
{
    private readonly IDiscountStrategyFactory _factory;

    public OrderService(IDiscountStrategyFactory factory)
    {
        _factory = factory;
    }

    public decimal CalculatePrice(string customerTypeKey, decimal amount)
    {
        var strategy = _factory.GetStrategy(customerTypeKey);
        return amount - strategy.GetDiscount(amount);
    }
}
