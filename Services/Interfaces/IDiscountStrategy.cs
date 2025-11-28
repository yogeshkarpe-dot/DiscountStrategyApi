namespace DiscountStrategyApi.Services.Interfaces;

public interface IDiscountStrategy
{
    string Key { get; }
    decimal GetDiscount(decimal amount);
}