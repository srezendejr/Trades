using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trades.Entities.Enum;

namespace Trades.Entities.Entities
{
    public class Trade
    {
        public string Id { get; set; }
        public EnumClientSector ClientSector { get; set; }
        public decimal Value {  get; set; }
        public EnumClassification Category { get; set; }
    }
}
