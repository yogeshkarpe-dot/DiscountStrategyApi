namespace DiscountStrategyApi.Services.Interfaces;

public interface IDiscountStrategyFactory
{
    IDiscountStrategy GetStrategy(string key);
}