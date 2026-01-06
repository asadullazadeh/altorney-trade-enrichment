using System.Collections.Concurrent;

namespace TradeEnrichment.Domain.ValueObjects
{
    public readonly struct ProductName : IEquatable<ProductName>
    {
        private const string MissingProductNameValue = "Missing Product Name";

        private static readonly ConcurrentDictionary<string, string> _pool = new(StringComparer.Ordinal);

        private static readonly ConcurrentDictionary<string, string>.AlternateLookup<ReadOnlySpan<char>> _lookup = _pool.GetAlternateLookup<ReadOnlySpan<char>>();

        public string Value { get; }

        private ProductName(string value) => Value = value;

        public static ProductName Create(ReadOnlySpan<char> name)
        {
            var trimmedName = name.Trim();
            if (trimmedName.IsWhiteSpace())
                return new ProductName(MissingProductNameValue);

            if (_lookup.TryGetValue(trimmedName, out var existing))
            {
                return new ProductName(existing);
            }

            string key = trimmedName.ToString();
            string pooledValue = _pool.GetOrAdd(key, key);

            return new ProductName(pooledValue);
        }

        public bool IsMissing => ReferenceEquals(Value, MissingProductNameValue);
        public bool IsValid => !IsMissing;

        public bool Equals(ProductName other) => Value == other.Value;
        public override bool Equals(object? obj) => obj is ProductName other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
    }
}
