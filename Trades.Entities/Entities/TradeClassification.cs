using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trades.Entities.Enum;

namespace Trades.Entities.Entities
{
    public class TradeClassification
    {
        public List<string> Categories { get; set; } = new();

        public Dictionary<EnumClassification, RiskCategorySummary> Summary { get; set; } = new();

        public string ProcessingTimeMs { get; set; }
    }
}
