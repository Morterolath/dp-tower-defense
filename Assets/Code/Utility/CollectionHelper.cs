using ManagedCollectionsExtended;

internal static class CollectionHelper
{
    internal static void CopyToList<T>(ManagedList<T>.ReadOnlySpan from, ManagedList<T> to)
    {
        to.ResizeUninitialized(from.Length);
        ManagedList<T>.Span to_span = to.AsSpan();

        for (int i = 0; i < from.Length; i++)
            to_span[i] = from[i];
    }
}