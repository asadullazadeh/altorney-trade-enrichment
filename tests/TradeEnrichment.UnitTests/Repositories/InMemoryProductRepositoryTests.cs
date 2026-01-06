using TradeEnrichment.Infrastructure.Repositories;

namespace TradeEnrichment.UnitTests.Repositories
{
    namespace TradeEnrichment.Tests.Repositories
    {
        public class InMemoryProductRepositoryTests
        {
            [Fact]
            public void TryGetName_ShouldReturnTrue_WhenProductExists()
            {
                // Arrange
                string path = Path.Combine(AppContext.BaseDirectory, "Resources", "largeSizeProduct.csv");
                var repository = new InMemoryProductRepository(path);
                int existingId = 1;

                // Act
                bool found = repository.TryGetName(existingId, out string name);

                // Assert
                Assert.True(found);
                Assert.False(string.IsNullOrEmpty(name));
            }

            [Fact]
            public void TryGetName_ShouldReturnFalse_WhenProductDoesNotExist()
            {
                // Arrange
                string path = Path.Combine(AppContext.BaseDirectory, "Resources", "largeSizeProduct.csv");
                var repository = new InMemoryProductRepository(path);
                int nonExistentId = 9999999;

                // Act
                bool found = repository.TryGetName(nonExistentId, out string name);

                // Assert
                Assert.False(found);
                Assert.Null(name);
            }
        }
    }
}
