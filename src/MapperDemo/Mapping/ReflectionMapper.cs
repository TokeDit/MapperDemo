using System.Collections.Concurrent;
using System.Reflection;

namespace MapperDemo.Mapping;

/// <summary>
/// Maps objects using reflection: the properties are found and copied at runtime.
/// This is the approach the source generator replaces. Two versions exist,
/// so the benchmark can show how much caching the PropertyInfo lookups helps.
/// </summary>
public static class ReflectionMapper
{
    // Remembers which property pairs to copy for each (source type, target type) combination,
    // so GetProperties() only runs once per combination. ConcurrentDictionary is thread-safe.
    private static readonly ConcurrentDictionary<(Type Source, Type Target), (PropertyInfo From, PropertyInfo To)[]> Cache = new();

    /// <summary>
    /// Copies matching properties from source to a new TTarget, looking them up on every call.
    /// </summary>
    /// <typeparam name="TTarget">The type to create. Must have a parameterless constructor.</typeparam>
    /// <param name="source">The object to copy from.</param>
    /// <returns>A new TTarget with every matching property copied.</returns>
    public static TTarget Map<TTarget>(object source) where TTarget : new()
    {
        var target = new TTarget();
        foreach ((PropertyInfo from, PropertyInfo to) in FindPairs(source.GetType(), typeof(TTarget)))
        {
            // GetValue/SetValue go through the slow dynamic path, and box value types like int
            to.SetValue(target, from.GetValue(source));
        }
        return target;
    }

    /// <summary>
    /// Same as Map, but the property pairs are cached, so only GetValue/SetValue run per call.
    /// </summary>
    /// <typeparam name="TTarget">The type to create. Must have a parameterless constructor.</typeparam>
    /// <param name="source">The object to copy from.</param>
    /// <returns>A new TTarget with every matching property copied.</returns>
    public static TTarget MapCached<TTarget>(object source) where TTarget : new()
    {
        var target = new TTarget();
        var pairs = Cache.GetOrAdd((source.GetType(), typeof(TTarget)), key => FindPairs(key.Source, key.Target));
        foreach ((PropertyInfo from, PropertyInfo to) in pairs)
        {
            to.SetValue(target, from.GetValue(source));
        }
        return target;
    }

    /// <summary>
    /// Finds the properties that exist on both types with the same name and type.
    /// A target property without a match is silently skipped: nothing tells the developer.
    /// </summary>
    /// <param name="sourceType">The type to read from.</param>
    /// <param name="targetType">The type to write to.</param>
    /// <returns>The pairs of properties to copy.</returns>
    private static (PropertyInfo From, PropertyInfo To)[] FindPairs(Type sourceType, Type targetType)
    {
        // LINQ: for each writable target property, look for a readable source property
        // with the same name and the exact same type, and keep only the ones found.
        return targetType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(to => to.CanWrite)
            .Select(to => (From: sourceType.GetProperty(to.Name, BindingFlags.Public | BindingFlags.Instance), To: to))
            .Where(pair => pair.From is { CanRead: true } && pair.From.PropertyType == pair.To.PropertyType)
            .Select(pair => (pair.From!, pair.To))
            .ToArray();
    }
}
