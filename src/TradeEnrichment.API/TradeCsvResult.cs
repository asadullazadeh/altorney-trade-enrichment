using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text;

namespace TradeEnrichment.API
{
    public class TradeCsvResult<T> : IActionResult
    {
        private readonly IAsyncEnumerable<T> _data;
        private readonly string _fileName;

        public TradeCsvResult(IAsyncEnumerable<T> data, string fileName)
        {
            _data = data;
            _fileName = fileName;
        }

        public async Task ExecuteResultAsync(ActionContext context)
        {
            var response = context.HttpContext.Response;
            response.ContentType = "text/csv";
            response.Headers.Append("Content-Disposition", $"attachment; filename={_fileName}");

            await using var writer = new StreamWriter(response.Body, Encoding.UTF8);
            await using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture));

            await csv.WriteRecordsAsync(_data, context.HttpContext.RequestAborted);
            await writer.FlushAsync();
        }
    }
}
