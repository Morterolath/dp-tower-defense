using ManagedCollectionsExtended;
using System.Collections.Generic;

internal static class CollectionHelper
{
    internal static void CopyToList<T>(ManagedList<T>.ReadOnlySpan from, ManagedList<T> to)
    {
        to.ResizeUninitialized(from.Length);
        ManagedList<T>.Span to_span = to.AsSpan();

        for (int i = 0; i < from.Length; i++)
            to_span[i] = from[i];
    }
    internal static void CopyToSet<T>(ManagedList<T>.ReadOnlySpan from, HashSet<T> to)
    {
        to.Clear();

        for (int i = 0; i < from.Length; i++)
            to.Add(from[i]);
    }
}