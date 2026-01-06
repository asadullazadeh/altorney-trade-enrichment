using TradeEnrichment.Domain.Common;
using TradeEnrichment.Domain.ValueObjects;

namespace TradeEnrichment.Domain.Entities
{
    public class Trade : Entity
    {
        public TradeDate Date { get; set; }
        public ProductId ProductId { get; set; }
        public Money Price { get; set; }

        private Trade(TradeDate date, ProductId productId, Money price)
        {
            Date = date;
            ProductId = productId;
            Price = price;
        }

        public static Result<Trade> Create(
             ReadOnlySpan<char> dateRaw,
             int productIdRaw,
             ReadOnlySpan<char> currencyRaw,
             decimal price)
        {
            var dateResult = TradeDate.Create(dateRaw);
            if (dateResult.IsFailure) return Result<Trade>.Failure("...");

            var productIdResult = ProductId.Create(productIdRaw);
            if (productIdResult.IsFailure) return Result<Trade>.Failure("...");

            var moneyResult = Money.Create(price, currencyRaw);
            if (moneyResult.IsFailure) return Result<Trade>.Failure("...");

            return Result<Trade>.Success(new Trade(
                dateResult.Value!,
                productIdResult.Value!,
                moneyResult.Value!));
        }
    }
}
