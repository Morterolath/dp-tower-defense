using Unity.Mathematics;

internal static class EnemyFactory
{
    internal static IEnemy CreateEnemy(EnemyType type, float2 position, float health)
    {
        switch (type)
        {
            case EnemyType.Goblin:
                return new GoblinEnemy(health, position, RenderResourcesSingleton.GoblinMesh, RenderResourcesSingleton.GoblinMaterial);
        }

        return null;
    }
}
