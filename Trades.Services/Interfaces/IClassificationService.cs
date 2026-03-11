using Trades.Entities.Entities;
using Trades.Entities.Enum;

namespace Trades.Services.Interfaces
{
    public interface IClassificationService
    {
        Task<IEnumerable<EnumClassification>> ReturnCategories(IEnumerable<Trade> trades);
        Task<TradeClassification> AnalyzeRisk(IEnumerable<Trade> trades);
    }
}
