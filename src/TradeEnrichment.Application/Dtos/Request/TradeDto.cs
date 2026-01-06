namespace TradeEnrichment.Application.Dtos.Request
{
    public class TradeDto
    {
        public string Date { get; set; }
        public int ProductId { get; set; }
        public string Currency { get; set; }
        public decimal Price { get; set; }
    }
}
