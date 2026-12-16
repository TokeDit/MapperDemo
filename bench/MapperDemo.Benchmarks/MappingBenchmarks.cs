using BenchmarkDotNet.Attributes;
using MapperDemo.Mapping;
using MapperDemo.Models;

namespace MapperDemo.Benchmarks;

/// <summary>
/// Compares four ways of mapping a Product to a ProductDto.
/// [MemoryDiagnoser] adds the memory allocated per call to the results table.
/// </summary>
[MemoryDiagnoser]
public class MappingBenchmarks
{
    // The same product is mapped in every benchmark, so only the mapping itself is measured
    private readonly Product _product = new()
    {
        Id = 42,
        Name = "Mechanical keyboard",
        Price = 899.95m,
        Stock = 12,
        Description = "75% layout, hot-swappable switches",
        CostPrice = 410m,
    };

    /// <summary>Hand-written code: the baseline that the others are compared to (Ratio = 1.00).</summary>
    [Benchmark(Baseline = true)]
    public ProductDto Manual() => ManualMapper.ToDto(_product);

    /// <summary>The method written by the source generator at compile time.</summary>
    [Benchmark]
    public ProductDto SourceGenerated() => _product.ToProductDto();

    /// <summary>Reflection with the PropertyInfo lookups cached.</summary>
    [Benchmark]
    public ProductDto ReflectionCached() => ReflectionMapper.MapCached<ProductDto>(_product);

    /// <summary>Reflection that looks up the properties again on every call.</summary>
    [Benchmark]
    public ProductDto ReflectionUncached() => ReflectionMapper.Map<ProductDto>(_product);
}
