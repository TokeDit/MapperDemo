using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace MapperDemo.Generators;

/// <summary>
/// An immutable array that compares by its contents instead of by reference.
/// ImmutableArray on its own compares by reference, which would make every model
/// look "changed" on each compilation and defeat the generator's caching.
/// </summary>
internal readonly struct EquatableArray<T> : IEquatable<EquatableArray<T>>, IEnumerable<T>
    where T : IEquatable<T>
{
    private readonly ImmutableArray<T> _items;

    // Wraps an existing immutable array
    public EquatableArray(ImmutableArray<T> items) => _items = items;

    // A default (uninitialised) struct is treated as an empty array
    private ImmutableArray<T> Items => _items.IsDefault ? ImmutableArray<T>.Empty : _items;

    // Number of items in the array
    public int Count => Items.Length;

    // Two arrays are equal when they hold equal items in the same order
    public bool Equals(EquatableArray<T> other) => Items.SequenceEqual(other.Items);

    // Object-level equality, forwarding to the typed version above
    public override bool Equals(object? obj) => obj is EquatableArray<T> other && Equals(other);

    // Combines the hash of every item, so equal arrays produce equal hashes
    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            foreach (T item in Items)
            {
                // 31 is a common prime multiplier for combining hash codes
                hash = hash * 31 + (item?.GetHashCode() ?? 0);
            }
            return hash;
        }
    }

    // Lets the array be used in foreach loops
    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)Items).GetEnumerator();

    // Non-generic version required by IEnumerable
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
