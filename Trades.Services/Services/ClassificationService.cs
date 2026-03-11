using System.Diagnostics;
using Trades.Entities.Entities;
using Trades.Entities.Enum;
using Trades.Services.Interfaces;

namespace Trades.Services.Services
{
    public class ClassificationService : IClassificationService
    {
        public async Task<IEnumerable<EnumClassification>> ReturnCategories(IEnumerable<Trade> trades)
        {
            var lst = trades.AsParallel().Select(t => Classify(t)).ToList();
            return lst;
        }

        public async Task<TradeClassification> AnalyzeRisk(IEnumerable<Trade> trades)
        {
            var stopwatch = Stopwatch.StartNew();

            var categories = trades
                .Select(Classify)
                .ToList();

            var summary = trades
                .Select((trade, index) => new
                {
                    Trade = trade,
                    Category = categories[index]
                })
                .GroupBy(x => x.Category)
                .ToDictionary(
                    g => g.Key,
                    g => new RiskCategorySummary
                    {
                        Count = g.Count(),
                        TotalValue = g.Sum(x => x.Trade.Value),
                        TopClient = g
                            .OrderByDescending(x => x.Trade.Value)
                            .First()
                            .Trade.Id
                    });

            stopwatch.Stop();

            return new TradeClassification
            {
                Categories = categories.Select(c => c.ToString()).ToList(),
                Summary = summary,
                ProcessingTimeMs = $"{stopwatch.ElapsedMilliseconds} ms"
            };
        }
        private EnumClassification Classify(Trade trade)
        {
            if (trade.Value < 1_000_000)
                return EnumClassification.LOWRISK;

            if (trade.ClientSector == EnumClientSector.Public)
                return EnumClassification.MEDIUMRISK;

            if (trade.ClientSector == EnumClientSector.Private)
                return EnumClassification.HIGHRISK;

            throw new ArgumentException("Invalid client sector");
        }
    }
}
