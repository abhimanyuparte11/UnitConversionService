namespace UnitConversion.Core.Services.Strategy;

public class WeightConversionStrategy : IConversionStrategy {
    public string Category => "weight";

    private static readonly Dictionary<string, double> ToBaseFactors = new(StringComparer.OrdinalIgnoreCase) {
        { "kg",        1.0            },
        { "kilogram",  1.0            },
        { "kilograms", 1.0            },
        { "g",         0.001          },
        { "gram",      0.001          },
        { "grams",     0.001          },
        { "lb",        0.45359237     },
        { "pound",     0.45359237     },
        { "pounds",    0.45359237     },
        { "oz",        0.028349523125 },
        { "ounce",     0.028349523125 },
        { "ounces",    0.028349523125 },
    };

    public bool Supports(string fromUnit, string toUnit) => ToBaseFactors.ContainsKey(fromUnit) && ToBaseFactors.ContainsKey(toUnit);

    public double Convert(double value, string fromUnit, string toUnit) {
        double valueInKg = value * ToBaseFactors[fromUnit];
        return valueInKg / ToBaseFactors[toUnit];
    }
}