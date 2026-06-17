using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Models;
using UnitConversionApi.Services;

namespace UnitConversionApi.Controllers
{
    [ApiController]
    [Route("api")]
    [Produces("application/json")]
    public class ConversionController : ControllerBase
    {
        private readonly IConversionService _conversionService;

        public ConversionController(IConversionService conversionService)
        {
            _conversionService = conversionService;
        }

        /// <summary>
        /// Convert a value from one unit to another.
        /// </summary>
        /// <param name="from">Source unit (e.g., meter, celsius, pound)</param>
        /// <param name="to">Target unit (e.g., foot, fahrenheit, kilogram)</param>
        /// <param name="value">Numerical value to convert</param>
        [HttpGet("convert")]
        [ProducesResponseType(typeof(ConversionResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        public IActionResult Convert(
            [FromQuery] string from,
            [FromQuery] string to,
            [FromQuery] double value)
        {
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                return BadRequest(new ErrorResponse { Error = "Both 'from' and 'to' query parameters are required." });

            try
            {
                var result = _conversionService.Convert(from, to, value);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ErrorResponse { Error = ex.Message });
            }
        }

        /// <summary>
        /// List all supported units, optionally filtered by category.
        /// </summary>
        /// <param name="category">Optional category filter (e.g., length, temperature, weight)</param>
        [HttpGet("units")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetUnits([FromQuery] string? category = null)
        {
            var units = _conversionService.GetSupportedUnits(category)
                .Select(u => new { u.Name, u.Category, u.BaseUnit })
                .OrderBy(u => u.Category)
                .ThenBy(u => u.Name);

            return Ok(units);
        }

        /// <summary>
        /// List all supported conversion categories.
        /// </summary>
        [HttpGet("categories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetCategories()
        {
            return Ok(_conversionService.GetCategories().OrderBy(c => c));
        }
    }
}
