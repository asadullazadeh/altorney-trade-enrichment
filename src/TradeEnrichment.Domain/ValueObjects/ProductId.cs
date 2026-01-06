using TradeEnrichment.Domain.Common;

namespace TradeEnrichment.Domain.ValueObjects
{
    public readonly struct ProductId : IEquatable<ProductId>, IComparable<ProductId>
    {
        public int Value { get; }

        private ProductId(int value)
        {
            Value = value;
        }

        public static Result<ProductId> Create(int value)
        {
            if (value <= 0)
                return Result<ProductId>.Failure("Product ID must be a positive integer.");

            return Result<ProductId>.Success(new ProductId(value));
        }

        public bool Equals(ProductId other) => Value == other.Value;

        public int CompareTo(ProductId other) => Value.CompareTo(other.Value);

        public static bool operator ==(ProductId left, ProductId right) => left.Value == right.Value;
        
        public static bool operator !=(ProductId left, ProductId right) => left.Value != right.Value;

        public override bool Equals(object? obj) => obj is ProductId other && Equals(other);
        
        public override int GetHashCode() => Value;
    }
}
