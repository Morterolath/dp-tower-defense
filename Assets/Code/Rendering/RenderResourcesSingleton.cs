using UnityEngine;

internal static class RenderResourcesSingleton
{
    internal static Mesh GoblinMesh;
    internal static Material GoblinMaterial;
    internal static Mesh ArcherTowerMesh;
    internal static Material ArcherTowerMaterial;
    internal static void Init(Mesh goblinMesh, Material goblinMaterial, Mesh archerTowerMesh, Material archerTowerMat)
    {
        GoblinMesh = goblinMesh;
        GoblinMaterial = goblinMaterial;
        ArcherTowerMesh = archerTowerMesh;
        ArcherTowerMaterial = archerTowerMat;
    }
}
