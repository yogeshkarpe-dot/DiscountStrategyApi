namespace DiscountStrategyApi;

public abstract record CalculatePriceRequest(string CustomerType, decimal Amount);