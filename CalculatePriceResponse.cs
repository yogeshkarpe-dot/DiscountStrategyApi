namespace DiscountStrategyApi;

public record CalculatePriceResponse(decimal OriginalAmount, decimal Discount, decimal FinalPrice, string CustomerType);