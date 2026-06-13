namespace UnitConversion.Core.Services;

using UnitConversion.Core.Services.Strategy;
using UnitConversion.Core.Exceptions;

public class ConversionService : IConversionService {
    private readonly IEnumerable<IConversionStrategy> _strategies;

    public ConversionService(IEnumerable<IConversionStrategy> strategies) {
        _strategies = strategies;
    }

    public double Convert(string category, double value, string fromUnit, string toUnit) {
         if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(fromUnit) || string.IsNullOrWhiteSpace(toUnit)) {
             throw new ArgumentException("Conversion parameters (category, fromUnit, toUnit) cannot be empty.");
         }

        if (fromUnit.Equals(toUnit, StringComparison.OrdinalIgnoreCase)){
         return value;
        }

        var strategy = _strategies.FirstOrDefault(s =>
            s.Category.Equals(category, StringComparison.OrdinalIgnoreCase) &&
            s.Supports(fromUnit, toUnit));

        if (strategy == null) {
            throw new UnsupportedConversionException($"Conversion from '{fromUnit}' to '{toUnit}' within category '{category}' is not supported.");
        }

        return strategy.Convert(value, fromUnit, toUnit);
    }
}