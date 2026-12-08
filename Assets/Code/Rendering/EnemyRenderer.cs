using ManagedCollectionsExtended;

internal static class EnemyRenderer
{
    internal static void Render(ManagedList<IEnemy>.ReadOnlySpan enemies, float gridTileSize)
    {
        for (int i = 0; i < enemies.Length; i++)
        {
            EntityRenderer.Render(enemies[i], gridTileSize);
            TextRendererSingleton.Render(enemies[i].GetHealthRenderUnit(), gridTileSize);
        }
    }
}
