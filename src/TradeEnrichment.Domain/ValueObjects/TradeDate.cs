using System.Globalization;
using TradeEnrichment.Domain.Common;

namespace TradeEnrichment.Domain.ValueObjects
{
    public readonly struct TradeDate
    {
        public DateTime Value { get; }

        private TradeDate(DateTime value)
        {
            Value = value;
        }

        public static Result<TradeDate> Create(ReadOnlySpan<char> value)
        {
            if (value.IsWhiteSpace())
                return Result<TradeDate>.Failure("Trade date is required.");

            if (!DateTime.TryParseExact(
                    value,
                    "yyyyMMdd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsed))
            {
                return Result<TradeDate>.Failure($"Invalid trade date format. Expected yyyyMMdd.");
            }

            return Result<TradeDate>.Success(new TradeDate(parsed));
        }
    }
}
