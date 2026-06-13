namespace UnitConversion.WebApi.Models;

using System.ComponentModel.DataAnnotations;

public record ConversionRequest(
    [Required(ErrorMessage = "Category is required.")]
    [MinLength(1, ErrorMessage = "Category cannot be empty.")]
    string Category,

    [Required(ErrorMessage = "Value is required.")]
    double Value,

    [Required(ErrorMessage = "FromUnit is required.")]
    [MinLength(1, ErrorMessage = "FromUnit cannot be empty.")]
    string FromUnit,

    [Required(ErrorMessage = "ToUnit is required.")]
    [MinLength(1, ErrorMessage = "ToUnit cannot be empty.")]
    string ToUnit
);