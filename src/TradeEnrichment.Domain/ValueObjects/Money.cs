using TradeEnrichment.Domain.Common;

namespace TradeEnrichment.Domain.ValueObjects
{
    public readonly struct Money : IEquatable<Money>, IComparable<Money>
    {
        public decimal Amount { get; }
        public Currency Currency { get; }

        private Money(decimal amount, Currency currency)
        {
            Amount = amount;
            Currency = currency;
        }

        public static Result<Money> Create(decimal amount, ReadOnlySpan<char> currencyCode)
        {
            if (amount < 0)
                return Result<Money>.Failure("Amount cannot be negative.");

            var currencyResult = Currency.Create(currencyCode);
            if (currencyResult.IsFailure)
                return Result<Money>.Failure(currencyResult.Error);

            return Result<Money>.Success(new Money(amount, currencyResult.Value!));
        }

        public bool Equals(Money other)
            => Amount == other.Amount && Currency.Equals(other.Currency);

        public int CompareTo(Money other)
        {
            if (!Currency.Equals(other.Currency))
                throw new InvalidOperationException("Different currencies");

            return Amount.CompareTo(other.Amount);
        }

        public override bool Equals(object? obj) => obj is Money other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Amount, Currency);
    }
}
