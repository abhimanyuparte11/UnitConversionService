using UnitConversion.Core.Services;
using UnitConversion.Core.Services.Strategy;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IConversionStrategy, LengthConversionStrategy>();
builder.Services.AddSingleton<IConversionStrategy, WeightConversionStrategy>();
builder.Services.AddSingleton<IConversionStrategy, TemperatureConversionStrategy>();
builder.Services.AddSingleton<IConversionService, ConversionService>();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
    app.MapScalarApiReference(options => {
        options.WithOpenApiRoutePattern("/openapi/v1.json");
    });
}

app.UseAuthorization();
app.MapControllers();
app.Run();