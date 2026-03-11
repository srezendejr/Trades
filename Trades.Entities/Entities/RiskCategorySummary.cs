using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Trades.Entities.Entities
{
    public class RiskCategorySummary
    {
        public int Count { get; set; }
        public decimal TotalValue { get; set; }
        public string TopClient { get; set; } = string.Empty;
    }
}
