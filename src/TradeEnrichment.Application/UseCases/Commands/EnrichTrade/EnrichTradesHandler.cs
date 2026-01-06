using CsvHelper;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using TradeEnrichment.Application.Dtos.Response;
using TradeEnrichment.Application.Services.Interfaces;
using TradeEnrichment.Domain.Entities;
using TradeEnrichment.Domain.Interfaces;

namespace TradeEnrichment.Application.UseCases.Commands.EnrichTrade
{
    public class EnrichTradesHandler : IStreamRequestHandler<EnrichTradesCommand, EnrichedTradeDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly ITradeEnrichmentService _enrichmentService;
        private readonly ILogger<EnrichTradesHandler> _logger;
        private readonly ITradeParserFactory _tradeParserFactory;
        private readonly int _maxDegreeOfParallelism;

        public EnrichTradesHandler(
            IProductRepository productRepository,
            ITradeEnrichmentService enrichmentService,
            ILogger<EnrichTradesHandler> logger,
            ITradeParserFactory tradeParserFactory)
        {
            _productRepository = productRepository;
            _enrichmentService = enrichmentService;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _maxDegreeOfParallelism = Environment.ProcessorCount;

            _logger.LogInformation(
                "EnrichTradesHandler initialized with parallelism: {Parallelism}",
                _maxDegreeOfParallelism);
            _tradeParserFactory = tradeParserFactory;
        }

        public async IAsyncEnumerable<EnrichedTradeDto> Handle(
            EnrichTradesCommand request,
            [EnumeratorCancellation] CancellationToken ct)
        {
            // var _tradeParser = _tradeParserFactory.GetParser(request.ContentType); // if needed in future JSON/CSV/etc.
            // _tradeParser.GetTradesAsync(request.TradeDataStream, ct);

            var inputChannel = Channel.CreateBounded<string>(new BoundedChannelOptions(10_000)
            {
                SingleWriter = true,
                SingleReader = false
            });

            var outputChannel = Channel.CreateUnbounded<EnrichedTradeDto>();

            var readerTask = Task.Run(async () =>
            {
                try
                {
                    using var reader = new StreamReader(request.TradeDataStream);
                    await reader.ReadLineAsync(ct);

                    while (!reader.EndOfStream && !ct.IsCancellationRequested)
                    {
                        var line = await reader.ReadLineAsync(ct);
                        if (line is not null)
                            await inputChannel.Writer.WriteAsync(line, ct);
                    }
                }
                finally
                {
                    inputChannel.Writer.Complete();
                }
            }, ct);

            var workers = Enumerable.Range(0, _maxDegreeOfParallelism)
                .Select(_ => Task.Run(async () =>
                {
                    await foreach (var line in inputChannel.Reader.ReadAllAsync(ct))
                    {
                        if (!TryParseLine(line, out var trade, out string _)) continue;

                        var enriched = _enrichmentService.EnrichTrade(trade, _productRepository);

                        var dto = new EnrichedTradeDto
                        {
                            Date = enriched.GetDate(),
                            ProductName = enriched.GetProductName(),
                            Currency = enriched.GetCurrency(),
                            Price = enriched.GetPrice()
                        };

                        await outputChannel.Writer.WriteAsync(dto, ct);
                    }
                }, ct))
                .ToArray();

            _ = Task.WhenAll(workers).ContinueWith(_ => outputChannel.Writer.Complete(), ct);

            await foreach (var enrichedDto in outputChannel.Reader.ReadAllAsync(ct))
            {
                yield return enrichedDto;
            }

            await readerTask;
        }

        private static bool TryParseLine(
             string line,
             out Trade trade,
             out string error)
        {
            trade = default!;
            error = string.Empty;

            ReadOnlySpan<char> span = line.AsSpan();

            int c1 = span.IndexOf(',');
            if (c1 < 0) return false;

            int c2 = span.Slice(c1 + 1).IndexOf(',');
            if (c2 < 0) return false;
            c2 += c1 + 1;

            int c3 = span.Slice(c2 + 1).IndexOf(',');
            if (c3 < 0) return false;
            c3 += c2 + 1;

            var dateSpan = span[..c1];
            var productIdSpan = span.Slice(c1 + 1, c2 - c1 - 1);
            var currencySpan = span.Slice(c2 + 1, c3 - c2 - 1);
            var priceSpan = span[(c3 + 1)..];

            if (!int.TryParse(productIdSpan, NumberStyles.None, CultureInfo.InvariantCulture, out var productId))
                return false;

            if (!decimal.TryParse(priceSpan, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var price))
                return false;

            var result = Trade.Create(dateSpan, productId, currencySpan, price);

            if (result.IsFailure)
                return false;

            trade = result.Value!;
            return true;
        }
    }
}
