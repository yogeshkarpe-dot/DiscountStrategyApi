using DiscountStrategyApi.Services.Interfaces;

namespace DiscountStrategyApi.Services;

public class RegularDiscountStrategy : IDiscountStrategy
{
    public string Key => "regular";
    public decimal GetDiscount(decimal amount) => amount * 0.05m;
}