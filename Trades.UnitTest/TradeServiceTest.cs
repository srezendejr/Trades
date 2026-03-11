using Trades.Entities.Entities;
using Trades.Entities.Enum;
using Trades.Services.Interfaces;
using Trades.Services.Services;

namespace Trades.UnitTest
{
    [TestClass]
    public sealed class TradeServiceTest
    {
        private IClassificationService classificationService;
        [TestInitialize]
        public void Setup()
        {
            classificationService = new ClassificationService();
        }
        [TestMethod]
        public async Task ReturnCategories_Should_Classify_Trades_Correctly()
        {
            // Arrange
            var trades = new List<Trade>
        {
            new Trade { Value = 2000000, ClientSector = EnumClientSector.Private },
            new Trade { Value = 400000, ClientSector = EnumClientSector.Public },
            new Trade { Value = 3000000, ClientSector = EnumClientSector.Public }
        };

            // Act
            var result = await classificationService.ReturnCategories(trades);

            // Assert
            var categories = result.ToList();

            Assert.AreEqual(EnumClassification.HIGHRISK, categories[0]);
            Assert.AreEqual(EnumClassification.LOWRISK, categories[1]);
            Assert.AreEqual(EnumClassification.MEDIUMRISK, categories[2]);
        }

        [TestMethod]
        public async Task AnalyzeRisk_Should_Return_Correct_Summary()
        {
            // Arrange
            var trades = new List<Trade>
    {
        new Trade { Id = "CLI003", Value = 2000000, ClientSector = EnumClientSector.Private },
        new Trade { Id = "CLI001", Value = 400000, ClientSector = EnumClientSector.Public },
        new Trade { Id = "CLI001", Value = 500000, ClientSector = EnumClientSector.Public },
        new Trade { Id = "CLI002", Value = 3000000, ClientSector = EnumClientSector.Public }
    };

            // Act
            var result = await classificationService.AnalyzeRisk(trades);

            // Assert
            Assert.AreEqual(4, result.Categories.Count);

            Assert.AreEqual(2, result.Summary[EnumClassification.LOWRISK].Count);
            Assert.AreEqual(900000, result.Summary[EnumClassification.LOWRISK].TotalValue);

            Assert.AreEqual(1, result.Summary[EnumClassification.MEDIUMRISK].Count);
            Assert.AreEqual(3000000, result.Summary[EnumClassification.MEDIUMRISK].TotalValue);

            Assert.AreEqual(1, result.Summary[EnumClassification.HIGHRISK].Count);
            Assert.AreEqual(2000000, result.Summary[EnumClassification.HIGHRISK].TotalValue);
        }

        [TestMethod]
        public async Task AnalyzeRisk_Should_Classify_LowRisk_When_Value_Less_Than_1M()
        {
            var trades = new List<Trade>
    {
        new Trade { Value = 500000, ClientSector = EnumClientSector.Private }
    };

            var result = await classificationService.AnalyzeRisk(trades);

            Assert.AreEqual("LOWRISK", result.Categories.First());
        }
    }
}
