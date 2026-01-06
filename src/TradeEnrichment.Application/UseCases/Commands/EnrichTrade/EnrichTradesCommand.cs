using MediatR;
using TradeEnrichment.Application.Dtos.Response;

namespace TradeEnrichment.Application.UseCases.Commands.EnrichTrade
{
    public class EnrichTradesCommand : IStreamRequest<EnrichedTradeDto>
    {
        public Stream TradeDataStream { get; }
        public EnrichTradesCommand(Stream stream) => TradeDataStream = stream;
    }
}
