using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace MapperDemo.Generators;

/// <summary>
/// The warnings and errors the generator can report. Each one shows up in the
/// editor and build output like any other compiler message, with its own ID.
/// </summary>
internal static class Diagnostics
{
    // Warning: a target property has no source property with the same name.
    // {0} = the target property, {1} = the source class.
    public static readonly DiagnosticDescriptor UnmappedProperty = new(
        id: "MAP001",
        title: "Target property is not mapped",
        messageFormat: "'{0}' has no matching property on '{1}' and will keep its default value",
        category: "MapperDemo",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    // Error: the names match, but the types don't, so the value can't be copied.
    // {0} = the property, {1} = "source type → target type".
    public static readonly DiagnosticDescriptor TypeMismatch = new(
        id: "MAP002",
        title: "Property types do not match",
        messageFormat: "Property '{0}' cannot be mapped because the types differ ({1})",
        category: "MapperDemo",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    // Looks up a descriptor by its ID (the model stores only the ID, to stay cache-friendly)
    public static DiagnosticDescriptor ById(string id) => id == TypeMismatch.Id ? TypeMismatch : UnmappedProperty;
}

/// <summary>
/// A diagnostic stored as plain values. Roslyn's Diagnostic and Location objects hold
/// references to whole syntax trees, which would break the generator's caching.
/// </summary>
internal sealed record DiagnosticInfo(string Id, string Arg0, string Arg1, LocationInfo? Location)
{
    // Builds the real Roslyn diagnostic when it is time to report it
    public Diagnostic ToDiagnostic() =>
        Diagnostic.Create(Diagnostics.ById(Id), Location?.ToLocation() ?? Microsoft.CodeAnalysis.Location.None, Arg0, Arg1);
}

/// <summary>A cache-friendly copy of a source location: file, character span and line span.</summary>
internal sealed record LocationInfo(string FilePath, TextSpan Span, LinePositionSpan LineSpan)
{
    // Copies the plain parts out of a Roslyn Location (null if it isn't in a source file)
    public static LocationInfo? From(Location? location) =>
        location?.SourceTree is null
            ? null
            : new LocationInfo(location.SourceTree.FilePath, location.SourceSpan, location.GetLineSpan().Span);

    // Turns it back into a Location, so the warning points at the right line in the editor
    public Location ToLocation() => Location.Create(FilePath, Span, LineSpan);
}
