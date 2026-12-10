using UnityEngine;

internal static class RenderResourcesSingleton
{
    internal static Mesh GoblinMesh;
    internal static Material GoblinMaterial;
    internal static Mesh ArmoredMesh;
    internal static Material ArmoredMaterial;
    internal static Mesh BossMesh;
    internal static Material BossMaterial;
    internal static Mesh ArcherTowerMesh;
    internal static Material ArcherTowerMaterial;
    internal static Mesh CannonTowerMesh;
    internal static Material CannonTowerMaterial;
    internal static Mesh IceTowerMesh;
    internal static Material IceTowerMaterial;
    internal static Mesh TowerPlacementVfxMesh;
    internal static Material TowerPlacementVfxMaterial;
    internal static Mesh RoadMesh;
    internal static Material RoadMaterial;
    internal static Mesh ProjMesh;
    internal static Material ProjMaterial;
    internal static void Init(
        Mesh goblinMesh, 
        Material goblinMaterial, 
        Mesh armoredMesh, 
        Material armoredMaterial, 
        Mesh bossMesh, 
        Material bossMaterial, 
        Mesh archerTowerMesh, 
        Material archerTowerMat,
        Mesh cannonTowerMesh, 
        Material cannonTowerMat,
        Mesh iceTowerMesh, 
        Material iceTowerMat,
        Mesh towerPlacementVfxMesh, 
        Material towerPlacementVfxMaterial,
        Mesh roadMesh, 
        Material roadMaterial,
        Mesh projMesh, 
        Material projMaterial)
    {
        GoblinMesh = goblinMesh;
        GoblinMaterial = goblinMaterial;
        ArmoredMesh = armoredMesh;
        ArmoredMaterial = armoredMaterial;
        BossMesh = bossMesh;
        BossMaterial = bossMaterial;
        ArcherTowerMesh = archerTowerMesh;
        ArcherTowerMaterial = archerTowerMat;
        CannonTowerMesh = cannonTowerMesh;
        CannonTowerMaterial = cannonTowerMat;
        IceTowerMesh = iceTowerMesh;
        IceTowerMaterial = iceTowerMat;
        TowerPlacementVfxMesh = towerPlacementVfxMesh;
        TowerPlacementVfxMaterial = towerPlacementVfxMaterial;
        RoadMesh = roadMesh;
        RoadMaterial = roadMaterial;
        ProjMesh = projMesh;
        ProjMaterial = projMaterial;
    }
}
