namespace DiscountStrategyApi.Services.Interfaces;

public interface IOrderService
{
    public decimal CalculatePrice(string customerTypeKey, decimal amount);
}