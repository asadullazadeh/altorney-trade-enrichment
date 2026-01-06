using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Text;
using TradeEnrichment.API;
using TradeEnrichment.API.Controllers;
using TradeEnrichment.Application.Dtos.Response;
using TradeEnrichment.Application.UseCases.Commands.EnrichTrade;

namespace TradeEnrichment.UnitTests.Controllers
{
    public class EnrichControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly EnrichController _controller;

        public EnrichControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new EnrichController(_mediatorMock.Object);
        }

        [Fact]
        public void EnrichTrades_ShouldReturnBadRequest_WhenFileIsNull()
        {
            // Act
            var result = _controller.EnrichTrades(null!, CancellationToken.None);

            // Assert
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public void EnrichTrades_ShouldReturnTradeCsvResult_WhenFileIsValid()
        {
            // Arrange
            var fileName = "test.csv";
            var content = "date,productId,currency,price\n20231201,1,USD,100";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(_ => _.OpenReadStream()).Returns(stream);
            fileMock.Setup(_ => _.FileName).Returns(fileName);
            fileMock.Setup(_ => _.Length).Returns(stream.Length);

            var mockResponse = AsyncEnumerable.Empty<EnrichedTradeDto>();

            _mediatorMock.Setup(m => m.CreateStream(It.IsAny<EnrichTradesCommand>(), It.IsAny<CancellationToken>())).Returns(mockResponse);

            // Act
            var result = _controller.EnrichTrades(fileMock.Object, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<TradeCsvResult<EnrichedTradeDto>>(result);

            _mediatorMock.Verify(m => m.CreateStream(
                It.IsAny<EnrichTradesCommand>(),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}
