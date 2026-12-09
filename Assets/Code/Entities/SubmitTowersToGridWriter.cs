using ManagedCollectionsExtended;

internal static class SubmitTowersToGridWriter
{
    internal static void Run(ManagedList<ITower>.ReadOnlySpan towers)
    {
        GridWriterSingleton writer = GridWriterSingleton.GetSingleton();
        for (int i = 0; i < towers.Length; i++)
            writer.Add(towers[i]);
    }
}