using DiscountStrategyApi.Services.Interfaces;

namespace DiscountStrategyApi.Services;

public class GoldDiscountStrategy : IDiscountStrategy
{
    public string Key => "gold";
    public decimal GetDiscount(decimal amount) => amount * 0.20m;
}