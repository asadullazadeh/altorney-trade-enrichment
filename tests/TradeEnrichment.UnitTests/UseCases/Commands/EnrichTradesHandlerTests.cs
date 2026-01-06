using Microsoft.Extensions.Logging;
using Moq;
using System.Text;
using TradeEnrichment.Application.Dtos.Response;
using TradeEnrichment.Application.Services.Interfaces;
using TradeEnrichment.Application.UseCases.Commands.EnrichTrade;
using TradeEnrichment.Domain.Entities;
using TradeEnrichment.Domain.Interfaces;
using TradeEnrichment.Domain.ValueObjects;

namespace TradeEnrichment.UnitTests.UseCases.Commands
{
    namespace TradeEnrichment.Tests.Handlers
    {
        public class EnrichTradesHandlerTests
        {
            private readonly Mock<IProductRepository> _mockProductRepository;
            private readonly Mock<ITradeEnrichmentService> _mockEnrichmentService;
            private readonly Mock<ILogger<EnrichTradesHandler>> _mockLogger;
            private readonly EnrichTradesHandler _handler;

            public EnrichTradesHandlerTests()
            {
                _mockProductRepository = new Mock<IProductRepository>();
                _mockEnrichmentService = new Mock<ITradeEnrichmentService>();
                _mockLogger = new Mock<ILogger<EnrichTradesHandler>>();

                _handler = new EnrichTradesHandler(
                    _mockProductRepository.Object,
                    _mockEnrichmentService.Object,
                    _mockLogger.Object);
            }

            [Fact]
            public void Constructor_ThrowsArgumentNullException_WhenLoggerIsNull()
            {
                // Act & Assert
                Assert.Throws<ArgumentNullException>(() =>
                    new EnrichTradesHandler(
                        _mockProductRepository.Object,
                        _mockEnrichmentService.Object,
                        null!));
            }

            [Fact]
            public async Task Handle_ProcessesValidCsvData_ReturnsEnrichedTrades()
            {
                // Arrange
                var csvData = @"Date,ProductId,Currency,Price
                                2024-01-01,100,USD,99.50
                                2024-01-02,101,EUR,150.75";

                var stream = CreateStreamFromString(csvData);
                var command = new EnrichTradesCommand(stream);

                var mockEnrichedTrade1 = new Mock<IEnrichedTrade>();
                mockEnrichedTrade1.Setup(x => x.GetDate()).Returns("2024-01-01");
                mockEnrichedTrade1.Setup(x => x.GetProductName()).Returns("Product A");
                mockEnrichedTrade1.Setup(x => x.GetCurrency()).Returns("USD");
                mockEnrichedTrade1.Setup(x => x.GetPrice()).Returns(99.50m);

                var mockEnrichedTrade2 = new Mock<IEnrichedTrade>();
                mockEnrichedTrade2.Setup(x => x.GetDate()).Returns("2024-01-02");
                mockEnrichedTrade2.Setup(x => x.GetProductName()).Returns("Product B");
                mockEnrichedTrade2.Setup(x => x.GetCurrency()).Returns("EUR");
                mockEnrichedTrade2.Setup(x => x.GetPrice()).Returns(150.75m);

                _mockEnrichmentService
                    .SetupSequence(x => x.EnrichTrade(It.IsAny<Trade>(), _mockProductRepository.Object))
                    .Returns((EnrichedTrade)mockEnrichedTrade1.Object)
                    .Returns((EnrichedTrade)mockEnrichedTrade2.Object);

                // Act
                var results = new List<EnrichedTradeDto>();
                await foreach (var result in _handler.Handle(command, CancellationToken.None))
                {
                    results.Add(result);
                }

                // Assert
                Assert.Equal(2, results.Count);
                Assert.Equal("2024-01-01", results[0].Date);
                Assert.Equal("Product A", results[0].ProductName);
                Assert.Equal("USD", results[0].Currency);
                Assert.Equal(99.50m, results[0].Price);
            }

            [Fact]
            public async Task Handle_SkipsInvalidLines_ProcessesValidOnes()
            {
                // Arrange
                var csvData = @"Date,ProductId,Currency,Price
2024-01-01,100,USD,99.50
invalid,line,data
2024-01-02,101,EUR,150.75
not-enough-fields,only-two";

                var stream = CreateStreamFromString(csvData);
                var command = new EnrichTradesCommand(stream);

                var mockEnrichedTrade1 = new Mock<IEnrichedTrade>();
                mockEnrichedTrade1.Setup(x => x.GetDate()).Returns("2024-01-01");
                mockEnrichedTrade1.Setup(x => x.GetProductName()).Returns("Product A");
                mockEnrichedTrade1.Setup(x => x.GetCurrency()).Returns("USD");
                mockEnrichedTrade1.Setup(x => x.GetPrice()).Returns(99.50m);

                var mockEnrichedTrade2 = new Mock<IEnrichedTrade>();
                mockEnrichedTrade2.Setup(x => x.GetDate()).Returns("2024-01-02");
                mockEnrichedTrade2.Setup(x => x.GetProductName()).Returns("Product B");
                mockEnrichedTrade2.Setup(x => x.GetCurrency()).Returns("EUR");
                mockEnrichedTrade2.Setup(x => x.GetPrice()).Returns(150.75m);

                _mockEnrichmentService
                    .SetupSequence(x => x.EnrichTrade(It.IsAny<Trade>(), _mockProductRepository.Object))
                    .Returns((EnrichedTrade)mockEnrichedTrade1.Object)
                    .Returns((EnrichedTrade)mockEnrichedTrade2.Object);

                // Act
                var results = new List<EnrichedTradeDto>();
                await foreach (var result in _handler.Handle(command, CancellationToken.None))
                {
                    results.Add(result);
                }

                // Assert
                Assert.Equal(2, results.Count); // Only valid lines processed
            }

            [Fact]
            public async Task Handle_HandlesEmptyStream_ReturnsNoResults()
            {
                // Arrange
                var csvData = "Date,ProductId,Currency,Price\n";
                var stream = CreateStreamFromString(csvData);
                var command = new EnrichTradesCommand(stream);

                // Act
                var results = new List<EnrichedTradeDto>();
                await foreach (var result in _handler.Handle(command, CancellationToken.None))
                {
                    results.Add(result);
                }

                // Assert
                Assert.Empty(results);
            }

            [Fact]
            public async Task Handle_ProcessesLargeDataSet_CompletesSuccessfully()
            {
                // Arrange
                var sb = new StringBuilder();
                sb.AppendLine("Date,ProductId,Currency,Price");

                for (int i = 0; i < 1000; i++)
                {
                    sb.AppendLine($"2024-01-{(i % 28) + 1:D2},{i},USD,{100 + i}.50");
                }

                var stream = CreateStreamFromString(sb.ToString());
                var command = new EnrichTradesCommand(stream);

                // Setup the enrichment service to return valid EnrichedTrade objects
                _mockEnrichmentService
                    .Setup(x => x.EnrichTrade(It.IsAny<Trade>(), _mockProductRepository.Object))
                    .Returns<Trade, IProductRepository>((trade, repo) =>
                    {
                        // Create a test double that implements the required interface methods
                        return EnrichedTrade.Create(
                            trade,
                            ProductName.Create($"Product {trade.ProductId.Value}")
                        );
                    });

                // Act
                var results = new List<EnrichedTradeDto>();
                await foreach (var result in _handler.Handle(command, CancellationToken.None))
                {
                    results.Add(result);
                }

                // Assert
                Assert.Equal(1000, results.Count);
                Assert.All(results, r =>
                {
                    Assert.NotNull(r.Date);
                    Assert.NotNull(r.ProductName);
                    Assert.NotNull(r.Currency);
                    Assert.True(r.Price >= 100m);
                });
            }

            [Fact]
            public async Task Handle_CancellationToken_StopsProcessing()
            {
                // Arrange
                var sb = new StringBuilder();
                sb.AppendLine("Date,ProductId,Currency,Price");

                for (int i = 0; i < 10000; i++)
                {
                    sb.AppendLine($"2024-01-01,{i},USD,100.00");
                }

                var stream = CreateStreamFromString(sb.ToString());
                var command = new EnrichTradesCommand(stream);
                var cts = new CancellationTokenSource();

                var mockEnrichedTrade1 = new Mock<IEnrichedTrade>();
                mockEnrichedTrade1.Setup(x => x.GetDate()).Returns("2024-01-01");
                mockEnrichedTrade1.Setup(x => x.GetProductName()).Returns("Product A");
                mockEnrichedTrade1.Setup(x => x.GetCurrency()).Returns("USD");
                mockEnrichedTrade1.Setup(x => x.GetPrice()).Returns(99.50m);

                var mockEnrichedTrade2 = new Mock<IEnrichedTrade>();
                mockEnrichedTrade2.Setup(x => x.GetDate()).Returns("2024-01-02");
                mockEnrichedTrade2.Setup(x => x.GetProductName()).Returns("Product B");
                mockEnrichedTrade2.Setup(x => x.GetCurrency()).Returns("EUR");
                mockEnrichedTrade2.Setup(x => x.GetPrice()).Returns(150.75m);

                _mockEnrichmentService
                    .SetupSequence(x => x.EnrichTrade(It.IsAny<Trade>(), _mockProductRepository.Object))
                    .Returns((EnrichedTrade)mockEnrichedTrade1.Object)
                    .Returns((EnrichedTrade)mockEnrichedTrade2.Object);

                // Act
                var results = new List<EnrichedTradeDto>();
                var processedCount = 0;

                try
                {
                    await foreach (var result in _handler.Handle(command, cts.Token))
                    {
                        results.Add(result);
                        processedCount++;

                        if (processedCount == 100)
                        {
                            cts.Cancel();
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    // Expected
                }

                // Assert
                Assert.True(results.Count < 10000, "Should have stopped processing due to cancellation");
            }

            [Theory]
            [InlineData("2024-01-01,abc,USD,100.00")] // Invalid product ID
            [InlineData("2024-01-01,100,USD,invalid")] // Invalid price
            [InlineData("2024-01-01,100")] // Missing fields
            [InlineData("2024-01-01")] // Only one field
            public async Task Handle_SkipsLineWithInvalidFormat(string invalidLine)
            {
                // Arrange
                var csvData = $"Date,ProductId,Currency,Price\n{invalidLine}\n2024-01-01,100,USD,99.50";
                var stream = CreateStreamFromString(csvData);
                var command = new EnrichTradesCommand(stream);

                var mockEnrichedTrade1 = new Mock<IEnrichedTrade>();
                mockEnrichedTrade1.Setup(x => x.GetDate()).Returns("2024-01-01");
                mockEnrichedTrade1.Setup(x => x.GetProductName()).Returns("Product A");
                mockEnrichedTrade1.Setup(x => x.GetCurrency()).Returns("USD");
                mockEnrichedTrade1.Setup(x => x.GetPrice()).Returns(99.50m);

                var mockEnrichedTrade2 = new Mock<IEnrichedTrade>();
                mockEnrichedTrade2.Setup(x => x.GetDate()).Returns("2024-01-02");
                mockEnrichedTrade2.Setup(x => x.GetProductName()).Returns("Product B");
                mockEnrichedTrade2.Setup(x => x.GetCurrency()).Returns("EUR");
                mockEnrichedTrade2.Setup(x => x.GetPrice()).Returns(150.75m);

                _mockEnrichmentService
                    .SetupSequence(x => x.EnrichTrade(It.IsAny<Trade>(), _mockProductRepository.Object))
                    .Returns((EnrichedTrade)mockEnrichedTrade1.Object)
                    .Returns((EnrichedTrade)mockEnrichedTrade2.Object);

                // Act
                var results = new List<EnrichedTradeDto>();
                await foreach (var result in _handler.Handle(command, CancellationToken.None))
                {
                    results.Add(result);
                }

                // Assert
                Assert.Single(results); // Only the valid line
            }

            [Fact]
            public async Task Handle_CallsEnrichmentService_WithCorrectParameters()
            {
                // Arrange
                var csvData = @"Date,ProductId,Currency,Price
2024-01-01,100,USD,99.50";

                var stream = CreateStreamFromString(csvData);
                var command = new EnrichTradesCommand(stream);

                var mockEnrichedTrade1 = new Mock<IEnrichedTrade>();
                mockEnrichedTrade1.Setup(x => x.GetDate()).Returns("2024-01-01");
                mockEnrichedTrade1.Setup(x => x.GetProductName()).Returns("Product A");
                mockEnrichedTrade1.Setup(x => x.GetCurrency()).Returns("USD");
                mockEnrichedTrade1.Setup(x => x.GetPrice()).Returns(99.50m);

                var mockEnrichedTrade2 = new Mock<IEnrichedTrade>();
                mockEnrichedTrade2.Setup(x => x.GetDate()).Returns("2024-01-02");
                mockEnrichedTrade2.Setup(x => x.GetProductName()).Returns("Product B");
                mockEnrichedTrade2.Setup(x => x.GetCurrency()).Returns("EUR");
                mockEnrichedTrade2.Setup(x => x.GetPrice()).Returns(150.75m);

                _mockEnrichmentService
                    .SetupSequence(x => x.EnrichTrade(It.IsAny<Trade>(), _mockProductRepository.Object))
                    .Returns((EnrichedTrade)mockEnrichedTrade1.Object)
                    .Returns((EnrichedTrade)mockEnrichedTrade2.Object);

                // Act
                var results = new List<EnrichedTradeDto>();
                await foreach (var result in _handler.Handle(command, CancellationToken.None))
                {
                    results.Add(result);
                }

                // Assert
                _mockEnrichmentService.Verify(
                    x => x.EnrichTrade(It.IsAny<Trade>(), _mockProductRepository.Object),
                    Times.Once);
            }

            private static Stream CreateStreamFromString(string data)
            {
                var bytes = Encoding.UTF8.GetBytes(data);
                return new MemoryStream(bytes);
            }
        }

        public interface IEnrichedTrade
        {
            string GetDate();
            string GetProductName();
            string GetCurrency();
            decimal GetPrice();
        }
    }
}
