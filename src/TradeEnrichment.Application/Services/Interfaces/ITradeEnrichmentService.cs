using TradeEnrichment.Domain.Entities;
using TradeEnrichment.Domain.Interfaces;

namespace TradeEnrichment.Application.Services.Interfaces
{
    public interface ITradeEnrichmentService
    {
        EnrichedTrade EnrichTrade(Trade trade, IProductRepository productRepository);
    }
}
