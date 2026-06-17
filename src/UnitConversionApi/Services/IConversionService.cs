using UnitConversionApi.Models;

namespace UnitConversionApi.Services
{
    public interface IConversionService
    {
        /// <summary>
        /// Converts a value from one unit to another.
        /// Returns a ConversionResult on success, or throws InvalidOperationException on invalid input.
        /// </summary>
        ConversionResult Convert(string from, string to, double value);

        /// <summary>
        /// Returns all supported units, optionally filtered by category.
        /// </summary>
        IEnumerable<UnitDefinition> GetSupportedUnits(string? category = null);

        /// <summary>
        /// Returns all supported category names.
        /// </summary>
        IEnumerable<string> GetCategories();
    }
}
