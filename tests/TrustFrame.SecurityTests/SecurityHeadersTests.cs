using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using TrustFrame.Web;
using Xunit;

namespace TrustFrame.SecurityTests
{
    public class SecurityHeadersTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public SecurityHeadersTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task ShouldSetXFrameOptionsHeader()
        {
            // Arrange
            var response = await _client.GetAsync("/");

            // Act
            response.EnsureSuccessStatusCode();

            // Assert
            Assert.True(response.Headers.Contains("X-Frame-Options"));
        }
    }
}
