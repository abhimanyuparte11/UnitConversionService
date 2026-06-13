namespace UnitConversion.WebApi.Models;

public record ConversionResponse(
    string Category,
    double OriginalValue,
    string FromUnit,
    double ConvertedValue,
    string ToUnit
);