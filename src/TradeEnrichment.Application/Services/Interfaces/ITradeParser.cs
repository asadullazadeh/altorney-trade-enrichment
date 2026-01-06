using System.Diagnostics;
using TradeEnrichment.Domain.Entities;

namespace TradeEnrichment.Application.Services.Interfaces
{
    public interface ITradeParser
    {
        IAsyncEnumerable<Trade> GetTradesAsync(Stream stream, CancellationToken cancellationToken);
    }
}
