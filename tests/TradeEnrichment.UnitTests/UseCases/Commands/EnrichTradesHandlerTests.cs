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
            private readonly Mock<ITradeParserFactory> _mockTradeParserFactory;
            private readonly EnrichTradesHandler _handler;

            public EnrichTradesHandlerTests()
            {
                _mockProductRepository = new Mock<IProductRepository>();
                _mockEnrichmentService = new Mock<ITradeEnrichmentService>();
                _mockLogger = new Mock<ILogger<EnrichTradesHandler>>();
                _mockTradeParserFactory = new Mock<ITradeParserFactory>();

                _handler = new EnrichTradesHandler(
                    _mockProductRepository.Object,
                    _mockEnrichmentService.Object,
                    _mockLogger.Object,
                    _mockTradeParserFactory.Object);
            }

            [Fact]
            public void Constructor_ThrowsArgumentNullException_WhenLoggerIsNull()
            {
                // Act & Assert
                Assert.Throws<ArgumentNullException>(() =>
                    new EnrichTradesHandler(
                        _mockProductRepository.Object,
                        _mockEnrichmentService.Object,
                        null!,
                        _mockTradeParserFactory.Object));
            }

            [Fact]
            public async Task Handle_ProcessesValidCsvData_ReturnsEnrichedTrades()
            {
                // Arrange
                var csvData = "Date,ProductId,Currency,Price\n" +
                              "20240101,100,USD,99.50\n" +
                              "20240102,101,EUR,150.75";

                var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvData));
                var command = new EnrichTradesCommand(stream, "text/csv");

                _mockEnrichmentService
                    .Setup(x => x.EnrichTrade(It.IsAny<Trade>(), It.IsAny<IProductRepository>()))
                    .Returns<Trade, IProductRepository>((trade, repo) =>
                        EnrichedTrade.Create(trade, ProductName.Create("Product A")));

                // Act
                var results = new List<EnrichedTradeDto>();
                await foreach (var result in _handler.Handle(command, CancellationToken.None))
                {
                    results.Add(result);
                }

                // Assert
                Assert.Equal(2, results.Count);
                Assert.Contains("2024", results[0].Date);
                Assert.Equal("Product A", results[0].ProductName);
                Assert.Equal("USD", results[0].Currency);
                Assert.Equal(99.50m, results[0].Price);
            }

            [Fact]
            public async Task Handle_SkipsInvalidLines_ProcessesValidOnes()
            {
                // Arrange
                var csvData = @"Date,ProductId,Currency,Price
20240101,100,USD,99.50
invalid,line,data
20240102,101,EUR,150.75
not-enough-fields,only-two";

                var stream = CreateStreamFromString(csvData);
                var command = new EnrichTradesCommand(stream, "text/csv");

                var callCount = 0;

                _mockEnrichmentService
                    .Setup(x => x.EnrichTrade(It.IsAny<Trade>(), It.IsAny<IProductRepository>()))
                    .Returns<Trade, IProductRepository>((trade, repo) =>
                    {
                        Interlocked.Increment(ref callCount);
                        return EnrichedTrade.Create(trade, ProductName.Create("name"));
                    });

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
                var command = new EnrichTradesCommand(stream, "text/csv");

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

                for (int i = 0; i <= 1000; i++)
                {
                    sb.AppendLine($"20240101,{i},USD,{100 + i}.50");
                }

                var stream = new MemoryStream(Encoding.UTF8.GetBytes(sb.ToString()));
                var command = new EnrichTradesCommand(stream, "text/csv");

                var callCount = 0;

                _mockEnrichmentService
                    .Setup(x => x.EnrichTrade(It.IsAny<Trade>(), It.IsAny<IProductRepository>()))
                    .Returns<Trade, IProductRepository>((trade, repo) =>
                    {
                        Interlocked.Increment(ref callCount);
                        return EnrichedTrade.Create(trade, ProductName.Create("name"));
                    });

                // Act
                var results = new List<EnrichedTradeDto>();
                await foreach (var result in _handler.Handle(command, CancellationToken.None))
                {
                    results.Add(result);
                }

                // Assert
                Assert.Equal(1000, results.Count);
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
                var command = new EnrichTradesCommand(stream, "text/csv");
                var cts = new CancellationTokenSource();

                var callCount = 0;

                _mockEnrichmentService
                    .Setup(x => x.EnrichTrade(It.IsAny<Trade>(), It.IsAny<IProductRepository>()))
                    .Returns<Trade, IProductRepository>((trade, repo) =>
                    {
                        Interlocked.Increment(ref callCount);
                        return EnrichedTrade.Create(trade, ProductName.Create("name"));
                    });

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
            [InlineData("20240101,abc,USD,100.00")] // Invalid product ID
            [InlineData("20240101,100,USD,invalid")] // Invalid price
            [InlineData("20240101,100")] // Missing fields
            [InlineData("20240101")] // Only one field
            public async Task Handle_SkipsLineWithInvalidFormat(string invalidLine)
            {
                // Arrange
                var csvData = $"Date,ProductId,Currency,Price\n{invalidLine}\n20240101,100,USD,99.50";
                var stream = CreateStreamFromString(csvData);
                var command = new EnrichTradesCommand(stream, "text/csv");

                var callCount = 0;

                _mockEnrichmentService
                    .Setup(x => x.EnrichTrade(It.IsAny<Trade>(), It.IsAny<IProductRepository>()))
                    .Returns<Trade, IProductRepository>((trade, repo) =>
                    {
                        Interlocked.Increment(ref callCount);
                        return EnrichedTrade.Create(trade, ProductName.Create("name"));
                    });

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
20240101,100,USD,99.50";

                var stream = CreateStreamFromString(csvData);
                var command = new EnrichTradesCommand(stream, "text/csv");

                var callCount = 0;

                _mockEnrichmentService
                    .Setup(x => x.EnrichTrade(It.IsAny<Trade>(), It.IsAny<IProductRepository>()))
                    .Returns<Trade, IProductRepository>((trade, repo) =>
                    {
                        Interlocked.Increment(ref callCount);
                        return EnrichedTrade.Create(trade, ProductName.Create("name"));
                    });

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
    }
}
