using System.Runtime.CompilerServices;
using System.Text.Json;
using TradeEnrichment.Application.Services.Interfaces;
using TradeEnrichment.Domain.Entities;

namespace TradeEnrichment.Infrastructure.Parsers
{
    public class JsonTradeParser : ITradeParser
    {
        public async IAsyncEnumerable<Trade> GetTradesAsync(Stream stream, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            var trades = JsonSerializer.DeserializeAsyncEnumerable<Trade>(stream, cancellationToken: cancellationToken);
            await foreach (var trade in trades)
            {
                if (trade != null) yield return trade;
            }
        }
    }
}
