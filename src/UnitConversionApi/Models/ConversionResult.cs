namespace UnitConversionApi.Models
{
    public class ConversionResult
    {
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public double InputValue { get; set; }
        public double ConvertedValue { get; set; }
    }

    public class ErrorResponse
    {
        public string Error { get; set; } = string.Empty;
    }
}
