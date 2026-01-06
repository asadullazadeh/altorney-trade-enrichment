using TradeEnrichment.Domain.Common;

namespace TradeEnrichment.Domain.ValueObjects
{
    public sealed class Currency : IEquatable<Currency>
    {
        public string Code { get; }

        private Currency(string code) => Code = code;

        public static Result<Currency> Create(ReadOnlySpan<char> code)
        {
            if (code.IsWhiteSpace())
                return Result<Currency>.Failure("Currency code cannot be empty");

            if (code.Length != 3)
                return Result<Currency>.Failure("Currency code must be exactly 3 characters");

            if (_lookup.TryGetValue(code, out var existing))
            {
                return Result<Currency>.Success(existing);
            }

            return Result<Currency>.Failure($"Unsupported currency: {code.ToString()}");
        }

        private static readonly Dictionary<string, Currency> _currencies = new()
        {
            { "USD", new Currency("USD") },
            { "GBP", new Currency("GBP") },
            { "EUR", new Currency("EUR") }
        };

        private static readonly Dictionary<string, Currency>.AlternateLookup<ReadOnlySpan<char>> _lookup = _currencies.GetAlternateLookup<ReadOnlySpan<char>>();

        public bool Equals(Currency? other) => other != null && Code == other.Code;

        public override int GetHashCode() => Code.GetHashCode();
    }
}
