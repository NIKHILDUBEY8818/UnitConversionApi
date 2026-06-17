namespace UnitConversionApi.Models
{
    public class UnitDefinition
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string BaseUnit { get; set; } = string.Empty;

        // Factor to convert this unit TO the base unit
        // e.g., 1 foot = 0.3048 meters (if base is meters)
        public double ToBaseFactor { get; set; }

        // For units that need offset conversion (e.g., temperature)
        public double ToBaseOffset { get; set; } = 0;

        public bool IsBaseUnit => Name.Equals(BaseUnit, StringComparison.OrdinalIgnoreCase);
    }
}
