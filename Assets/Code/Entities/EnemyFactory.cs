using Unity.Mathematics;

internal static class EnemyFactory
{
    internal static IEnemy CreateEnemy(EnemyType type, float2 position, float health)
    {
        switch (type)
        {
            case EnemyType.Goblin:
                return new GoblinEnemy(health, position, RenderResourcesSingleton.GoblinMesh, RenderResourcesSingleton.GoblinMaterial);
            case EnemyType.Armored:
                return new ArmoredEnemy(health, position, RenderResourcesSingleton.ArcherTowerMesh, RenderResourcesSingleton.ArmoredMaterial);
            case EnemyType.Boss:
                return new BossEnemy(health, position, RenderResourcesSingleton.BossMesh, RenderResourcesSingleton.BossMaterial);
        }

        return null;
    }
}
