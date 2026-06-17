using System.ComponentModel.DataAnnotations;

namespace UnitConversionApi.Models
{
    public class ConversionRequest
    {
        [Required(ErrorMessage = "'from' unit is required.")]
        public string From { get; set; } = string.Empty;

        [Required(ErrorMessage = "'to' unit is required.")]
        public string To { get; set; } = string.Empty;

        [Required(ErrorMessage = "'value' is required.")]
        public double Value { get; set; }
    }
}
