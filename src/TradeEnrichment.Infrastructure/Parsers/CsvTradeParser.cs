using System.Globalization;
using System.Runtime.CompilerServices;
using TradeEnrichment.Application.Services.Interfaces;
using TradeEnrichment.Domain.Entities;

namespace TradeEnrichment.Infrastructure.Parsers
{
    public class CsvTradeParser : ITradeParser
    {
        public async IAsyncEnumerable<Trade> GetTradesAsync(Stream stream, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            using var reader = new StreamReader(stream);

            await reader.ReadLineAsync(cancellationToken);

            while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
            {
                var line = await reader.ReadLineAsync(cancellationToken);
                if (string.IsNullOrWhiteSpace(line)) continue;

                if (TryParseLine(line, out var trade))
                {
                    yield return trade;
                }
            }
        }

        private static bool TryParseLine(string line, out Trade trade)
        {
            trade = default!;
            ReadOnlySpan<char> span = line.AsSpan().Trim();

            int c1 = span.IndexOf(',');
            if (c1 < 0) return false;

            int c2 = span.Slice(c1 + 1).IndexOf(',');
            if (c2 < 0) return false;
            c2 += c1 + 1;

            int c3 = span.Slice(c2 + 1).IndexOf(',');
            if (c3 < 0) return false;
            c3 += c2 + 1;

            var dateSpan = span[..c1];
            var productIdSpan = span.Slice(c1 + 1, c2 - c1 - 1);
            var currencySpan = span.Slice(c2 + 1, c3 - c2 - 1);
            var priceSpan = span[(c3 + 1)..];

            if (!int.TryParse(productIdSpan, NumberStyles.None, CultureInfo.InvariantCulture, out var productId))
                return false;

            if (!decimal.TryParse(priceSpan, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var price))
                return false;

            var result = Trade.Create(dateSpan, productId, currencySpan, price);
            if (result.IsFailure) return false;

            trade = result.Value!;
            return true;
        }
    }
}
