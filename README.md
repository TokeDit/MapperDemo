# MapperDemo: replacing reflection with an incremental source generator

A small .NET 10 demo that maps a `Product` to a `ProductDto` in two ways:

- **Reflection** (`src/MapperDemo/Mapping/ReflectionMapper.cs`): finds and copies the properties at runtime.
- **Source generator** (`src/MapperDemo.Generators/MapToGenerator.cs`): writes a `ToProductDto()` method at compile time for every class marked `[MapTo(typeof(...))]`.

## Projects

| Project | What it is |
| --- | --- |
| `src/MapperDemo.Generators` | The incremental source generator (netstandard2.0) |
| `src/MapperDemo` | Console demo: models, reflection mapper, hand-written mapper |
| `bench/MapperDemo.Benchmarks` | BenchmarkDotNet comparison of the four approaches |

## Run it

```
dotnet run --project src/MapperDemo
dotnet run -c Release --project bench/MapperDemo.Benchmarks
```

The generated files are written to `src/MapperDemo/obj/Debug/net10.0/generated/` when you build.
In Visual Studio you can also find them under Dependencies → Analyzers → MapperDemo.Generators.

## Diagnostics the generator reports

| ID | Severity | When |
| --- | --- | --- |
| MAP001 | Warning | A DTO property has no property with the same name on the source class |
| MAP002 | Error | The names match but the types differ |

`ProductSummaryDto.Title` triggers MAP001 on purpose, to show the difference from reflection,
which silently leaves the property empty.

## If the generator changes don't show up

The compiler server and the IDE keep the old generator DLL loaded. Run `dotnet build-server shutdown`, or restart the IDE.
