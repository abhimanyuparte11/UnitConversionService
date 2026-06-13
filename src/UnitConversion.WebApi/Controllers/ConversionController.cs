namespace UnitConversion.WebApi.Controllers;

using Microsoft.AspNetCore.Mvc;
using UnitConversion.Core.Services;
using UnitConversion.Core.Exceptions;
using UnitConversion.WebApi.Models;

[ApiController]
[Route("api/[controller]")]
public class ConversionController : ControllerBase {
    private readonly IConversionService _conversionService;

    public ConversionController(IConversionService conversionService) {
        _conversionService = conversionService;
    }

    [HttpPost("convert")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ConversionResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Convert([FromBody] ConversionRequest request) {
        try {
            var result = _conversionService.Convert(request.Category, request.Value, request.FromUnit, request.ToUnit);
            return Ok(new ConversionResponse(request.Category, request.Value, request.FromUnit, result, request.ToUnit));
        }
        catch (UnsupportedConversionException ex) {
            return BadRequest(new { error = ex.Message });
        }
        catch (ArgumentException ex) {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception) {
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }
}