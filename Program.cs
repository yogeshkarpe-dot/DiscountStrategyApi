using DiscountStrategyApi;
using DiscountStrategyApi.Services;
using DiscountStrategyApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register discount strategies
builder.Services.AddTransient<IDiscountStrategy, RegularDiscountStrategy>();
builder.Services.AddTransient<IDiscountStrategy, PremiumDiscountStrategy>();
builder.Services.AddTransient<IDiscountStrategy, GoldDiscountStrategy>();

// Register factory
builder.Services.AddSingleton<IDiscountStrategyFactory, DiscountStrategyFactory>();

//Register services
builder.Services.AddScoped<IOrderService, OrderService>();  

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/calculate-price", (CalculatePriceRequest request, IOrderService orderService) =>
    {
        try
        {
            var finalPrice = orderService.CalculatePrice(request.CustomerType, request.Amount);
            return Results.Ok(new CalculatePriceResponse(
                request.Amount,
                request.Amount - finalPrice,
                finalPrice,
                request.CustomerType
            ));
        }
        catch (InvalidOperationException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    })
    .WithName("CalculatePrice")
    .Produces<CalculatePriceResponse>()
    .Produces(400);

app.MapGet("/strategies", () =>
    {
        var availableStrategies = new[] { "regular", "premium", "gold" }
            .Select(key => new { key, discount = GetDiscountPercentage(key) })
            .ToList();

        return Results.Ok(availableStrategies);

        static string GetDiscountPercentage(string key) => key switch
        {
            "regular" => "5%",
            "premium" => "30%",
            "gold" => "20%",
            _ => "Unknown"
        };
    })
    .WithName("GetStrategies")
    .Produces<List<object>>();

app.Run();