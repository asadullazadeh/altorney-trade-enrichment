using System.Collections.Immutable;
using TradeEnrichment.Domain.Interfaces;

namespace TradeEnrichment.Infrastructure.Repositories
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly ImmutableDictionary<int, string> _products;

        public InMemoryProductRepository(string path = "Resources/largeSizeProduct.csv")
        {
            //var path = "Resources/largeSizeProduct.csv";

            var fullPath = Path.GetFullPath(path);
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"Could not find a part of the path [5555]: {fullPath}");
            }

            _products = File.ReadLines(path)
                .Skip(1)
                .Select(line => line.Split(','))
                .ToImmutableDictionary(
                    x => int.Parse(x[0]),
                    x => x[1]
                );
        }

        public bool TryGetName(int productId, out string name) => _products.TryGetValue(productId, out name);
    }
}
