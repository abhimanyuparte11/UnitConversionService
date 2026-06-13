namespace UnitConversion.Core.Services.Strategy;

public class TemperatureConversionStrategy : IConversionStrategy {
    public string Category => "temperature";

    private static readonly Dictionary<string, char> UnitMap = new(StringComparer.OrdinalIgnoreCase) {
        { "c",           'c' },
        { "celsius",     'c' },
        { "f",           'f' },
        { "fahrenheit",  'f' },
        { "k",           'k' },
        { "kelvin",      'k' }
    };

    public bool Supports(string fromUnit, string toUnit) =>
        UnitMap.ContainsKey(fromUnit) && UnitMap.ContainsKey(toUnit);

    public double Convert(double value, string fromUnit, string toUnit) {
        char from = UnitMap[fromUnit];
        char to   = UnitMap[toUnit];

        if (from == to) return value;

        double celsius = from switch {
            'c' => value,
            'f' => (value - 32) * 5 / 9,
            'k' => value - 273.15,
            _   => throw new ArgumentException($"Unsupported unit: {fromUnit}")
        };

        return to switch {
            'c' => celsius,
            'f' => (celsius * 9 / 5) + 32,
            'k' => celsius + 273.15,
            _   => throw new ArgumentException($"Unsupported unit: {toUnit}")
        };
    }
}