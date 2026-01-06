# Enrichment API – High-Performance Trade Processing

## Overview

The **Enrichment API** is a high-throughput, low-latency data processing pipeline designed to enrich large volumes of trade records against a product catalog with minimal memory usage and near-zero allocations.

In a benchmark run, the API successfully processed **1,048,576 trade records** and enriched them against a **79,992-row product catalog** in approximately **14 seconds**, achieving a peak throughput of **27.6 MB/s**.

The implementation leverages **.NET 10 high-performance primitives** such as `Span<T>`, `System.Threading.Channels`, and `AlternateLookup` to maximize CPU utilization while keeping Garbage Collection (GC) overhead extremely low.

---

## Performance Metrics

- **Trades processed:** 1,048,576  
- **Product catalog size:** 79,992 records  
- **Processing time:** ~14 seconds  
- **Heap allocations during lookups:** Zero  
- **Memory usage:** Constant (no full-file buffering)

---

## Technical Details

### Massive Lookup Efficiency

- Executes **1,048,576 lookups** against a **79,992-row** in-memory dictionary.
- Uses **`.NET 10 AlternateLookup<ReadOnlySpan<char>>`** for dictionary access.
- Enables **zero heap allocations** for string keys.
- Significantly reduces GC pressure compared to traditional `string`-based lookups.
- Support multi-format trade parsing (CSV, JSON)

---

### Streaming & Backpressure-Aware Processing

- The input file is **never fully loaded into memory**.
- Records are processed incrementally in **streamed chunks**.
- Built on **`System.Threading.Channels`** to:
  - Apply backpressure
  - Control memory growth
  - Sustain stable throughput under load

Despite processing more than **1.1 million total rows**, memory usage remains flat throughout execution.

---

### Concurrent Execution

- Parsing and enrichment are distributed across all available CPU cores.
- Concurrency is controlled via `_maxDegreeOfParallelism`.
- Maintains streaming output while processing records in parallel.

This approach ensures optimal CPU utilization without sacrificing ordering or stability.

---

## Technology Stack

- **.NET 10**
- Mediatr Library
- `Span<T>` / `ReadOnlySpan<T>`
- `System.Threading.Channels`
- `AlternateLookup`
- Fully streaming, allocation-aware pipeline design

---

## Summary

The Enrichment API demonstrates how modern .NET primitives can be combined to build a highly efficient data processing pipeline capable of handling millions of records in seconds with predictable memory usage and minimal GC impact.

This design is well-suited for financial data processing, large-scale ETL workloads, and performance-critical backend systems.

### Installation

1. **Clone the Repository**:
   ```bash
   git clone https://github.com/asadullazadeh/altorney-trade-enrichment.git
   ```
   
2. **Run the Application**:
   ```bash
   dotnet run --project src/TradeEnrichment.API
   ```
3.
	```cmd
   curl -X POST "http://localhost:5278/api/v1/enrich" -F "file=@C:\Users\tasadullazadeh\Desktop\middleSizeTrade.csv" -o C:\Users\tasadullazadeh\Desktop\enriched_trades.csv
   ```

[![result_trdae.png](https://s6.iimage.su/s/06/gPBBN2GxZaszdWmZMoncgkFdtaS9o5MZbPCCf1bY.png)](https://iimg.su/i/PBBN2G)
------

## Project Improvement Summary

While the current implementation is highly optimized for performance and memory efficiency, several enhancements could be introduced to improve **maintainability**, **robustness**, and **long-term scalability**.

Although **CsvHelper** is convenient and easy to use, it is reflection-heavy and introduces overhead when processing large datasets. For high-volume workloads, manual CSV parsing using `Span<T>` combined with **channel-based parallelism** provides significantly better throughput and lower memory pressure. This represents a conscious trade-off of simplicity for performance.

From a code quality and maintainability perspective, adding **StyleCop** would help enforce consistent coding standards across the codebase. Introducing the **Unit of Work** pattern could also be beneficial if transactional or persistence-related logic becomes more complex in the future.

The project could be further strengthened by adding **Integration Tests** to validate end-to-end behavior and ensure correctness under real-world conditions. In addition, implementing **global error handling** and **structured logging** would improve observability, troubleshooting, and production readiness.

From an architectural standpoint, a more comprehensive application of **Domain-Driven Design (DDD)** patterns—such as aggregates, repositories, and domain services—could be implemented if the domain logic grows in complexity. Furthermore, documenting all public methods would improve readability and make onboarding easier for future contributors.

Finally, it is important to acknowledge the **trade-offs** involved. Some of these improvements may introduce additional complexity and risk **overengineering**. Any enhancements should be carefully balanced against the project’s primary goals, particularly its focus on performance and simplicity.


