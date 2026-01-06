using TradeEnrichment.Application.Dtos.Response;

namespace TradeEnrichment.Application.UseCases.Commands.EnrichTrade
{
    public record EnrichTradesResponse
    {
        public List<EnrichedTradeDto> EnrichedTrades { get; set; }
        public List<string> ValidationErrors { get; set; }
    }
}
