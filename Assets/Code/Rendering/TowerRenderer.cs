using ManagedCollectionsExtended;

internal static class TowerRenderer
{
    internal static void Render(ManagedList<ITower>.ReadOnlySpan towers, float gridTileSize)
    {
        for (int i = 0; i < towers.Length; i++)
        {
            EntityRenderer.Render(towers[i], gridTileSize);
            TextRendererSingleton.Render(towers[i].GetIDRenderUnit(), gridTileSize);
        }
    }
}

internal static class ProjectileRenderer
{
    internal static void Render(ManagedList<IProjectile>.ReadOnlySpan projectiles, float gridTileSize)
    {
        for (int i = 0; i < projectiles.Length; i++)
        {
            EntityRenderer.Render(projectiles[i], gridTileSize);
        }
    }
}
