using BenchmarkDotNet.Running;
using MapperDemo.Benchmarks;

// Runs every [Benchmark] method in MappingBenchmarks and prints a results table.
// Run with: dotnet run -c Release --project bench/MapperDemo.Benchmarks
BenchmarkRunner.Run<MappingBenchmarks>();
