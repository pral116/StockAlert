using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriceWorkerService.Services
{
    public record FinnhubResponse(
        decimal c, // current price
        decimal d, // change
        decimal dp // percent change
    );
}
