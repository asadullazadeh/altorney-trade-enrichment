using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TradeEnrichment.Application.Dtos.Response;
using TradeEnrichment.Application.UseCases.Commands.EnrichTrade;

namespace TradeEnrichment.API.Controllers
{
    [Route("api/v1/enrich")]
    [ApiController]
    public class EnrichController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EnrichController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Processes large scale trade data files and returns an enriched CSV file which uses high-performance streaming
        /// </summary>
        /// <remarks>
        /// 
        /// **Request Format:**
        /// - Content-Type: `multipart/form-data`
        /// - File: A CSV file containing trade records (date, productId, currency, price)
        ///
        /// </remarks>
        /// <param name="file">The CSV file containing trade data to be enriched.</param>
        /// <param name="cancellationToken">Propagates notification that operations should be canceled</param>
        /// <returns>A downloadable CSV file containing enriched trade data</returns>
        /// <response code="200">Returns the enriched CSV file successfully</response>
        /// <response code="400">If the uploaded file is null, empty, or invalid</response>
        [HttpPost]
        [DisableRequestSizeLimit] // Allow large file uploads
        [RequestFormLimits(MultipartBodyLengthLimit = 500_000_000)] // Set max request size to 500 MB
        [Consumes("multipart/form-data")]
        [Produces("text/csv")]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status400BadRequest)]
        public IActionResult EnrichTrades([Required] IFormFile file, CancellationToken cancellationToken)
        {
            if (file is null) return BadRequest();

            var tradeStream = _mediator.CreateStream(new EnrichTradesCommand(file.OpenReadStream(), file.ContentType), cancellationToken);

            return new TradeCsvResult<EnrichedTradeDto>(tradeStream, "enriched_trades.csv");
        }
    }
}
