using TradeEnrichment.Application.Services.Interfaces;
using TradeEnrichment.Domain.Entities;
using TradeEnrichment.Domain.Interfaces;
using TradeEnrichment.Domain.ValueObjects;

namespace TradeEnrichment.Application.Services
{
    public class TradeEnrichmentService : ITradeEnrichmentService
    {
        public EnrichedTrade EnrichTrade(Trade trade, IProductRepository productRepository)
        {
            productRepository.TryGetName(trade.ProductId.Value, out string productName);
            return EnrichedTrade.Create(trade, ProductName.Create(productName));
        }
    }
}
