namespace TradeEnrichment.Application.Services.Interfaces
{
    public interface ITradeParserFactory
    {
        ITradeParser GetParser(string contentType);
    }
}
