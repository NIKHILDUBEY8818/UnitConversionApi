using UnitConversionApi.Data;
using UnitConversionApi.Models;

namespace UnitConversionApi.Services
{
    public class ConversionService : IConversionService
    {
        public ConversionResult Convert(string from, string to, double value)
        {
            var fromUnit = UnitRegistry.Find(from)
                ?? throw new InvalidOperationException($"Unknown unit: '{from}'. Use GET /api/units to see supported units.");

            var toUnit = UnitRegistry.Find(to)
                ?? throw new InvalidOperationException($"Unknown unit: '{to}'. Use GET /api/units to see supported units.");

            if (!fromUnit.Category.Equals(toUnit.Category, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    $"Cannot convert between different categories: '{fromUnit.Category}' and '{toUnit.Category}'.");

            double converted = ConvertValue(value, fromUnit, toUnit);

            return new ConversionResult
            {
                From = fromUnit.Name,
                To = toUnit.Name,
                Category = fromUnit.Category,
                InputValue = value,
                ConvertedValue = Math.Round(converted, 6)
            };
        }

        public IEnumerable<UnitDefinition> GetSupportedUnits(string? category = null) =>
            string.IsNullOrWhiteSpace(category)
                ? UnitRegistry.All
                : UnitRegistry.GetByCategory(category);

        public IEnumerable<string> GetCategories() => UnitRegistry.GetCategories();

        // ── Conversion logic ─────────────────────────────────────────────────────
        // Step 1: convert input unit → base unit  (using factor + offset)
        // Step 2: convert base unit → target unit (reverse the target's factor + offset)
        //
        // General formula:
        //   baseValue  = (inputValue  * fromUnit.ToBaseFactor) + fromUnit.ToBaseOffset
        //   outputValue = (baseValue  - toUnit.ToBaseOffset)   / toUnit.ToBaseFactor
        //
        // This works for linear units (offset = 0) and temperature-style units alike.

        private static double ConvertValue(double value, UnitDefinition from, UnitDefinition to)
        {
            double baseValue = (value * from.ToBaseFactor) + from.ToBaseOffset;
            double result    = (baseValue - to.ToBaseOffset) / to.ToBaseFactor;
            return result;
        }
    }
}
