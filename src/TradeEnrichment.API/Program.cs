using TradeEnrichment.Application.Behaviors;
using TradeEnrichment.Application.Services;
using TradeEnrichment.Application.Services.Interfaces;
using TradeEnrichment.Application.UseCases.Commands.EnrichTrade;
using TradeEnrichment.Domain.Interfaces;
using TradeEnrichment.Infrastructure.Parsers;
using TradeEnrichment.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Infrastructure
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();

// Application
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(EnrichTradesHandler).Assembly);
    cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
    //cfg.AddOpenBehavior(typeof(ValidationBehavior<,>)); // not implemented
    cfg.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxNzk5MTkzNjAwIiwiaWF0IjoiMTc2NzY5MTg3NSIsImFjY291bnRfaWQiOiIwMTliOTJhNTIzZWY3MTk2OTkzYjY2NWUzMzE1MGQ2ZCIsImN1c3RvbWVyX2lkIjoiY3RtXzAxa2U5YWF4ZmE5d2dnc2Y4YWg1dHlqNmZwIiwic3ViX2lkIjoiLSIsImVkaXRpb24iOiIwIiwidHlwZSI6IjIifQ.LVL3dRzwD1iyecn_7OoZcLDHYNfltWfG4TMwVFjXLQzhjPYCcQdyLWy76vn6n-uNNZ-ea_C19yJ0nFjz7TZY_Vv_iyE9T-OsvtjRhdHjYZcNzgq-Ba0yr5n8EYFSGqVFmdk5aGhPBIvNRCzOq9ywm2QiceXypToYf6L7iwYbIDAnR1jwy86-OgkYUyCXzDUiOQ3mfmt5gLr6l3oQFGn7m6DboNHk7VvwTKDuu1u9UPCrbTBzt7XWHya-3qW96BCGINyYF0E3iv_YoERfSlQ4YdKoC4uv3CuqHZMXbBsggUR0tv9A229S1tPWdJY3y26EWL1_ef_4A4maHAQMYJ0yDA"; // could be dynamic based on environment
});

builder.Services.AddSingleton<CsvTradeParser>();
builder.Services.AddSingleton<JsonTradeParser>();
builder.Services.AddSingleton<ITradeEnrichmentService, TradeEnrichmentService>();

builder.Services.AddSingleton<ITradeParserFactory, TradeParserFactory>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
