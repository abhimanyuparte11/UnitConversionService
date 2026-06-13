namespace UnitConversion.Core.Exceptions;

using System;

public class UnsupportedConversionException : Exception{
    public UnsupportedConversionException() : base() { }

    public UnsupportedConversionException(string message) : base(message) { }

    public UnsupportedConversionException(string message, Exception innerException) : base(message, innerException) { }
}