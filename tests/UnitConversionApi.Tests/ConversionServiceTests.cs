using FluentAssertions;
using UnitConversionApi.Services;
using Xunit;

namespace UnitConversionApi.Tests
{
    public class ConversionServiceTests
    {
        private readonly ConversionService _service = new();

        // ── Length ───────────────────────────────────────────────────────────────

        [Fact]
        public void Convert_MetersToFeet_ReturnsCorrectValue()
        {
            var result = _service.Convert("meter", "foot", 1);
            result.ConvertedValue.Should().BeApproximately(3.28084, 0.0001);
            result.Category.Should().Be("length");
        }

        [Fact]
        public void Convert_KilometersToMiles_ReturnsCorrectValue()
        {
            var result = _service.Convert("kilometer", "mile", 1);
            result.ConvertedValue.Should().BeApproximately(0.621371, 0.0001);
        }

        [Fact]
        public void Convert_SameUnit_ReturnsOriginalValue()
        {
            var result = _service.Convert("meter", "meter", 42);
            result.ConvertedValue.Should().Be(42);
        }

        // ── Temperature ──────────────────────────────────────────────────────────

        [Fact]
        public void Convert_CelsiusToFahrenheit_ReturnsCorrectValue()
        {
            var result = _service.Convert("celsius", "fahrenheit", 0);
            result.ConvertedValue.Should().BeApproximately(32.0, 0.0001);
        }

        [Fact]
        public void Convert_BoilingPointCToF_ReturnsCorrectValue()
        {
            var result = _service.Convert("celsius", "fahrenheit", 100);
            result.ConvertedValue.Should().BeApproximately(212.0, 0.0001);
        }

        [Fact]
        public void Convert_CelsiusToKelvin_ReturnsCorrectValue()
        {
            var result = _service.Convert("celsius", "kelvin", 0);
            result.ConvertedValue.Should().BeApproximately(273.15, 0.0001);
        }

        [Fact]
        public void Convert_FahrenheitToCelsius_ReturnsCorrectValue()
        {
            var result = _service.Convert("fahrenheit", "celsius", 98.6);
            result.ConvertedValue.Should().BeApproximately(37.0, 0.01);
        }

        // ── Weight ───────────────────────────────────────────────────────────────

        [Fact]
        public void Convert_KilogramsToPounds_ReturnsCorrectValue()
        {
            var result = _service.Convert("kilogram", "pound", 1);
            result.ConvertedValue.Should().BeApproximately(2.20462, 0.0001);
        }

        [Fact]
        public void Convert_PoundsToGrams_ReturnsCorrectValue()
        {
            var result = _service.Convert("pound", "gram", 1);
            result.ConvertedValue.Should().BeApproximately(453.592, 0.01);
        }

        // ── Volume ───────────────────────────────────────────────────────────────

        [Fact]
        public void Convert_GallonsToLiters_ReturnsCorrectValue()
        {
            var result = _service.Convert("gallon", "liter", 1);
            result.ConvertedValue.Should().BeApproximately(3.78541, 0.0001);
        }

        // ── Error cases ──────────────────────────────────────────────────────────

        [Fact]
        public void Convert_UnknownFromUnit_ThrowsInvalidOperationException()
        {
            Action act = () => _service.Convert("parsec", "meter", 1);
            act.Should().Throw<InvalidOperationException>()
               .WithMessage("*parsec*");
        }

        [Fact]
        public void Convert_UnknownToUnit_ThrowsInvalidOperationException()
        {
            Action act = () => _service.Convert("meter", "lightyear", 1);
            act.Should().Throw<InvalidOperationException>()
               .WithMessage("*lightyear*");
        }

        [Fact]
        public void Convert_CrossCategoryConversion_ThrowsInvalidOperationException()
        {
            Action act = () => _service.Convert("meter", "kilogram", 1);
            act.Should().Throw<InvalidOperationException>()
               .WithMessage("*Cannot convert between different categories*");
        }

        // ── GetSupportedUnits ─────────────────────────────────────────────────────

        [Fact]
        public void GetSupportedUnits_NoFilter_ReturnsAllUnits()
        {
            var units = _service.GetSupportedUnits();
            units.Should().NotBeEmpty();
        }

        [Fact]
        public void GetSupportedUnits_CategoryFilter_ReturnsOnlyThatCategory()
        {
            var units = _service.GetSupportedUnits("length");
            units.Should().NotBeEmpty();
            units.Should().OnlyContain(u => u.Category == "length");
        }

        // ── GetCategories ─────────────────────────────────────────────────────────

        [Fact]
        public void GetCategories_ReturnsAllExpectedCategories()
        {
            var categories = _service.GetCategories().ToList();
            categories.Should().Contain(new[] { "length", "temperature", "weight", "volume", "speed", "area" });
        }
    }
}
