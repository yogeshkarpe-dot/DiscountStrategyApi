using DiscountStrategyApi.Services.Interfaces;

namespace DiscountStrategyApi.Services;

public class PremiumDiscountStrategy : IDiscountStrategy
{
    public string Key => "premium";
    public decimal GetDiscount(decimal amount) => amount * 0.30m;
}