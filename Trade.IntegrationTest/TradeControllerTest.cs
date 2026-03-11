using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net.Http.Json;
using Trades.Entities.Entities;

namespace Trade.IntegrationTest
{
    [TestClass]
    public sealed class TradeControllerTest
    {
        private static WebApplicationFactory<Program> _factory;
        private static HttpClient _client;

        [ClassInitialize]
        public static void Setup(TestContext context)
        {
            _factory = new WebApplicationFactory<Program>();
            _client = _factory.CreateClient();
        }

        [TestMethod]
        public async Task AnalyzeRisk_Endpoint_Should_Return_Valid_Response()
        {
            var trades = new[]
            {
            new { value = 2000000, clientSector = "Private", id = "CLI003" },
            new { value = 400000, clientSector = "Public", id = "CLI001" }
        };

            var response = await _client.PostAsJsonAsync("/api/trade/AnalyzeRisk", trades);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<TradeClassification>();

            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Categories.Count);
        }
    }
}
