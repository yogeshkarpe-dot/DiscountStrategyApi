using DiscountStrategyApi.Services.Interfaces;

namespace DiscountStrategyApi.Services;

public class DiscountStrategyFactory : IDiscountStrategyFactory
{
    private readonly Dictionary<string, IDiscountStrategy> _strategies;

    public DiscountStrategyFactory(IEnumerable<IDiscountStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(s => s.Key, s => s, StringComparer.OrdinalIgnoreCase);
    }

    public IDiscountStrategy GetStrategy(string key)
    {
        return _strategies.TryGetValue(key, out var strategy) 
            ? strategy 
            : throw new InvalidOperationException($"No discount strategy registered for key '{key}'.");
    }
}