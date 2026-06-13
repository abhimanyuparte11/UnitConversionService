namespace UnitConversion.Core.Services.Strategy;

public class LengthConversionStrategy : IConversionStrategy {
    public string Category => "length";

    private static readonly Dictionary<string, double> ToBaseFactors = new(StringComparer.OrdinalIgnoreCase) {
        { "m",           1.0    },
        { "meter",       1.0    },
        { "meters",      1.0    },
        { "cm",          0.01   },
        { "centimeter",  0.01   },
        { "centimeters", 0.01   },
        { "mm",          0.001  },
        { "millimeter",  0.001  },
        { "millimeters", 0.001  },
        { "km",          1000.0 },
        { "kilometer",   1000.0 },
        { "kilometers",  1000.0 },
        { "ft",          0.3048 },
        { "foot",        0.3048 },
        { "feet",        0.3048 },
        { "inch",        0.0254 },
        { "inches",      0.0254 },
        { "in",          0.0254 },
        { "yd",          0.9144 },
        { "yard",        0.9144 },
        { "yards",       0.9144 },
    };

    public bool Supports(string fromUnit, string toUnit) =>
        ToBaseFactors.ContainsKey(fromUnit) && ToBaseFactors.ContainsKey(toUnit);

    public double Convert(double value, string fromUnit, string toUnit) {
        double valueInMeters = value * ToBaseFactors[fromUnit];
        return valueInMeters / ToBaseFactors[toUnit];
    }
}