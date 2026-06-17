using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using UnitConversionApi.Models;
using Xunit;

namespace UnitConversionApi.Tests
{
    public class ConversionControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ConversionControllerIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Convert_ValidRequest_Returns200WithResult()
        {
            var response = await _client.GetAsync("/api/convert?from=meter&to=foot&value=1");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ConversionResult>();
            result.Should().NotBeNull();
            result!.ConvertedValue.Should().BeApproximately(3.28084, 0.0001);
            result.Category.Should().Be("length");
        }

        [Fact]
        public async Task Convert_UnknownUnit_Returns400()
        {
            var response = await _client.GetAsync("/api/convert?from=parsec&to=meter&value=1");
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Convert_CrossCategory_Returns400()
        {
            var response = await _client.GetAsync("/api/convert?from=meter&to=kilogram&value=1");
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetUnits_NoFilter_ReturnsAllUnits()
        {
            var response = await _client.GetAsync("/api/units");
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetUnits_CategoryFilter_ReturnsFilteredUnits()
        {
            var response = await _client.GetAsync("/api/units?category=temperature");
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetCategories_Returns200WithList()
        {
            var response = await _client.GetAsync("/api/categories");
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var categories = await response.Content.ReadFromJsonAsync<List<string>>();
            categories.Should().Contain("length");
            categories.Should().Contain("temperature");
        }
    }
}
