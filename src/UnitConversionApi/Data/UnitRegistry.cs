using UnitConversionApi.Models;

namespace UnitConversionApi.Data
{
    /// <summary>
    /// Central registry of all supported units.
    /// Each unit stores a factor (and optional offset) to convert it to its category's base unit.
    ///
    /// Design note: Currently hardcoded for simplicity, but this class is the only place
    /// that needs to change when units are sourced from a database in future iterations.
    /// Temperature is a special case — it uses both factor and offset due to non-linear conversion.
    /// </summary>
    public static class UnitRegistry
    {
        private static readonly List<UnitDefinition> _units = new()
        {
            // ── LENGTH (base: meter) ──────────────────────────────────────────────
            new() { Name = "meter",      Category = "length",      BaseUnit = "meter", ToBaseFactor = 1.0 },
            new() { Name = "kilometer",  Category = "length",      BaseUnit = "meter", ToBaseFactor = 1000.0 },
            new() { Name = "centimeter", Category = "length",      BaseUnit = "meter", ToBaseFactor = 0.01 },
            new() { Name = "millimeter", Category = "length",      BaseUnit = "meter", ToBaseFactor = 0.001 },
            new() { Name = "mile",       Category = "length",      BaseUnit = "meter", ToBaseFactor = 1609.344 },
            new() { Name = "yard",       Category = "length",      BaseUnit = "meter", ToBaseFactor = 0.9144 },
            new() { Name = "foot",       Category = "length",      BaseUnit = "meter", ToBaseFactor = 0.3048 },
            new() { Name = "inch",       Category = "length",      BaseUnit = "meter", ToBaseFactor = 0.0254 },
            new() { Name = "nautical mile", Category = "length",   BaseUnit = "meter", ToBaseFactor = 1852.0 },

            // ── WEIGHT / MASS (base: kilogram) ───────────────────────────────────
            new() { Name = "kilogram",   Category = "weight",      BaseUnit = "kilogram", ToBaseFactor = 1.0 },
            new() { Name = "gram",       Category = "weight",      BaseUnit = "kilogram", ToBaseFactor = 0.001 },
            new() { Name = "milligram",  Category = "weight",      BaseUnit = "kilogram", ToBaseFactor = 0.000001 },
            new() { Name = "pound",      Category = "weight",      BaseUnit = "kilogram", ToBaseFactor = 0.453592 },
            new() { Name = "ounce",      Category = "weight",      BaseUnit = "kilogram", ToBaseFactor = 0.0283495 },
            new() { Name = "ton",        Category = "weight",      BaseUnit = "kilogram", ToBaseFactor = 1000.0 },
            new() { Name = "stone",      Category = "weight",      BaseUnit = "kilogram", ToBaseFactor = 6.35029 },

            // ── TEMPERATURE (base: celsius) ───────────────────────────────────────
            // Formula: valueInBase = (value * ToBaseFactor) + ToBaseOffset
            // Celsius:    C = C * 1 + 0
            // Fahrenheit: C = (F - 32) * 5/9  → factor = 5/9,  offset = -32 * 5/9 = -17.7778
            // Kelvin:     C = K - 273.15       → factor = 1,    offset = -273.15
            new() { Name = "celsius",    Category = "temperature", BaseUnit = "celsius", ToBaseFactor = 1.0,          ToBaseOffset = 0.0 },
            new() { Name = "fahrenheit", Category = "temperature", BaseUnit = "celsius", ToBaseFactor = 5.0 / 9.0,   ToBaseOffset = -32.0 * (5.0 / 9.0) },
            new() { Name = "kelvin",     Category = "temperature", BaseUnit = "celsius", ToBaseFactor = 1.0,          ToBaseOffset = -273.15 },

            // ── VOLUME (base: liter) ──────────────────────────────────────────────
            new() { Name = "liter",          Category = "volume",  BaseUnit = "liter", ToBaseFactor = 1.0 },
            new() { Name = "milliliter",     Category = "volume",  BaseUnit = "liter", ToBaseFactor = 0.001 },
            new() { Name = "gallon",         Category = "volume",  BaseUnit = "liter", ToBaseFactor = 3.78541 },
            new() { Name = "quart",          Category = "volume",  BaseUnit = "liter", ToBaseFactor = 0.946353 },
            new() { Name = "pint",           Category = "volume",  BaseUnit = "liter", ToBaseFactor = 0.473176 },
            new() { Name = "cup",            Category = "volume",  BaseUnit = "liter", ToBaseFactor = 0.236588 },
            new() { Name = "fluid ounce",    Category = "volume",  BaseUnit = "liter", ToBaseFactor = 0.0295735 },
            new() { Name = "cubic meter",    Category = "volume",  BaseUnit = "liter", ToBaseFactor = 1000.0 },

            // ── SPEED (base: meter per second) ───────────────────────────────────
            new() { Name = "meter per second",     Category = "speed", BaseUnit = "meter per second", ToBaseFactor = 1.0 },
            new() { Name = "kilometer per hour",   Category = "speed", BaseUnit = "meter per second", ToBaseFactor = 1.0 / 3.6 },
            new() { Name = "mile per hour",        Category = "speed", BaseUnit = "meter per second", ToBaseFactor = 0.44704 },
            new() { Name = "knot",                 Category = "speed", BaseUnit = "meter per second", ToBaseFactor = 0.514444 },
            new() { Name = "foot per second",      Category = "speed", BaseUnit = "meter per second", ToBaseFactor = 0.3048 },

            // ── AREA (base: square meter) ─────────────────────────────────────────
            new() { Name = "square meter",      Category = "area", BaseUnit = "square meter", ToBaseFactor = 1.0 },
            new() { Name = "square kilometer",  Category = "area", BaseUnit = "square meter", ToBaseFactor = 1_000_000.0 },
            new() { Name = "square foot",       Category = "area", BaseUnit = "square meter", ToBaseFactor = 0.092903 },
            new() { Name = "square inch",       Category = "area", BaseUnit = "square meter", ToBaseFactor = 0.00064516 },
            new() { Name = "square mile",       Category = "area", BaseUnit = "square meter", ToBaseFactor = 2_589_988.0 },
            new() { Name = "acre",              Category = "area", BaseUnit = "square meter", ToBaseFactor = 4046.86 },
            new() { Name = "hectare",           Category = "area", BaseUnit = "square meter", ToBaseFactor = 10_000.0 },
        };

        public static IReadOnlyList<UnitDefinition> All => _units.AsReadOnly();

        public static UnitDefinition? Find(string name) =>
            _units.FirstOrDefault(u => u.Name.Equals(name.Trim().ToLowerInvariant(), StringComparison.OrdinalIgnoreCase));

        public static IEnumerable<UnitDefinition> GetByCategory(string category) =>
            _units.Where(u => u.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        public static IEnumerable<string> GetCategories() =>
            _units.Select(u => u.Category).Distinct(StringComparer.OrdinalIgnoreCase);
    }
}
