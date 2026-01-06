namespace TradeEnrichment.Domain.Interfaces
{
    public interface IProductRepository
    {
        bool TryGetName(int productId, out string name);
    }
}
