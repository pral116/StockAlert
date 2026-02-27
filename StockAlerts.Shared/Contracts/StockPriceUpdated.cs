using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockAlerts.Shared.Contracts
{
    public record StockPriceUpdated(string Ticker, decimal NewPrice, DateTime UpdatedAt);
}
