using Microsoft.Extensions.DependencyInjection;
using TradeEnrichment.Application.Services.Interfaces;

namespace TradeEnrichment.Infrastructure.Parsers
{
    public class TradeParserFactory : ITradeParserFactory
    {
        private readonly IServiceProvider _serviceProvider;
        
        public TradeParserFactory(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        public ITradeParser GetParser(string contentType)
        {
            return contentType switch
            {
                "text/csv" => _serviceProvider.GetRequiredService<CsvTradeParser>(),
                "application/json" => _serviceProvider.GetRequiredService<JsonTradeParser>(),
                _ => _serviceProvider.GetRequiredService<CsvTradeParser>()
            };
        }
    }
}
