namespace TradeEnrichment.Application.Dtos.Response
{
    public class EnrichedTradeDto
    {
        public string Date { get; set; }
        public string ProductName { get; set; }
        public string Currency { get; set; }
        public decimal Price { get; set; }
    }
}
