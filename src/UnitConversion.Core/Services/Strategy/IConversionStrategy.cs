namespace UnitConversion.Core.Services.Strategy;
public interface IConversionStrategy {
    string Category { get; }
    bool Supports(string fromUnit, string toUnit);
    double Convert(double value, string fromUnit, string toUnit);
}