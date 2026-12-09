using ManagedCollectionsExtended;

internal static class RoadRenderer
{
    internal static void Render(ManagedList<Road>.ReadOnlySpan roads, float gridTileSize)
    {
        for (int i = 0; i < roads.Length; i++)
            EntityRenderer.Render(roads[i], gridTileSize);
    }
}
