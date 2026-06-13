namespace UnitConversion.Tests;

using System;
using System.Collections.Generic;
using Xunit;

using UnitConversion.Core.Services;
using UnitConversion.Core.Services.Strategy;
using UnitConversion.Core.Exceptions;

public class ConversionServiceTests
{
    private readonly ConversionService conversionService;

    public ConversionServiceTests() {
        var strategies = new List<IConversionStrategy>{
            new LengthConversionStrategy(),
            new WeightConversionStrategy(),
            new TemperatureConversionStrategy()
        };

        conversionService = new ConversionService(strategies);
    }

    [Theory]
    [InlineData("length", 1, "m", "meters", 1)]
    [InlineData("length", 1, "m", "cm", 100)]
    [InlineData("length", 3.28084, "ft", "m", 1)]
    [InlineData("length", 1, "inch", "cm", 2.54)]
    public void Convert_WithValidLengthUnits_ReturnsExpectedValue(
        string category, double value, string fromUnit, string toUnit, double expectedValue)
    {
        // Act
        double result = conversionService.Convert(category, value, fromUnit, toUnit);

        // Assert
        Assert.Equal(expectedValue, result, 4);
    }

    [Theory]
    [InlineData("weight", 1, "kg", "g", 1000)]
    [InlineData("weight", 2.20462, "lb", "kg", 1)]
    public void Convert_WithValidWeightUnits_ReturnsExpectedValue(
        string category, double value, string fromUnit, string toUnit, double expectedValue)
    {
        // Act
        double result = conversionService.Convert(category, value, fromUnit, toUnit);

        // Assert
        Assert.Equal(expectedValue, result, 4);
    }

    [Theory]
    [InlineData("temperature", 0, "c", "f", 32)]
    [InlineData("temperature", 100, "c", "f", 212)]
    [InlineData("temperature", 32, "fahrenheit", "celsius", 0)]
    [InlineData("temperature", 0, "k", "c", -273.15)]
    public void Convert_WithValidTemperatureUnits_ReturnsExpectedValue(
        string category, double value, string fromUnit, string toUnit, double expectedValue)
    {
        // Act
        double result = conversionService.Convert(category, value, fromUnit, toUnit);

        // Assert
        Assert.Equal(expectedValue, result, 2);
    }

    [Fact]
    public void Convert_WithInvalidCategory_ThrowsUnsupportedConversionException()
    {
        // Arrange
        string invalidCategory = "volume";

        // Act & Assert
        var exception = Assert.Throws<UnsupportedConversionException>(() =>
            conversionService.Convert(invalidCategory, 10, "liters", "gallons"));

        Assert.Contains("is not supported", exception.Message);
    }

    [Fact]
    public void Convert_WithUnsupportedUnitsWithinCategory_ThrowsUnsupportedConversionException()
    {
        // Arrange
        string category = "length";

        // Act & Assert
        var exception = Assert.Throws<UnsupportedConversionException>(() =>
            conversionService.Convert(category, 10, "meters", "invalidUnit"));

        Assert.Contains("is not supported", exception.Message);
    }
}