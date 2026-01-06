using TradeEnrichment.Domain.Common;
using TradeEnrichment.Domain.ValueObjects;

namespace TradeEnrichment.Domain.Entities
{
    public class EnrichedTrade : Entity
    {
        public TradeDate Date { get; private set; }
        public ProductName ProductName { get; private set; }
        public Money Price { get; private set; }

        private EnrichedTrade(TradeDate date, ProductName productName, Money price)
        {
            Date = date;
            ProductName = productName;
            Price = price;
        }

        public static EnrichedTrade Create(Trade trade, ProductName productName)
        {
            if (trade == null)
                throw new ArgumentNullException(nameof(trade));

            return new EnrichedTrade(
                trade.Date,
                productName,
                trade.Price);
        }

        public string GetDate() => Date.Value.ToString("yyyyMMdd");
        public string GetProductName() => ProductName.Value;
        public string GetCurrency() => Price.Currency.Code;
        public decimal GetPrice() => Price.Amount;
        public bool HasMissingProduct() => ProductName.IsMissing;
    }
}
