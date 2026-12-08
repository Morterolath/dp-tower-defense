using Unity.Mathematics;

internal static class TowerFactory
{
    internal static ITower CreateTower(TowerType type, float2 position)
    {
        switch (type)
        {
            case TowerType.Archer:
                return new ArcherTower(position, RenderResourcesSingleton.ArcherTowerMesh, RenderResourcesSingleton.ArcherTowerMaterial);
        }

        return null;
    }
}
