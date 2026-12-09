using System;
using Unity.Mathematics;

internal static class TowerFactory
{
    internal static ITower CreateTower(TowerType type, float2 position, string id, string[] upgrades, StrategyType strategy)
    {
        UpgradeType[] upgrades_enum = new UpgradeType[upgrades.Length];
        for (int i = 0; i < upgrades.Length; i++)
            upgrades_enum[i] = EnumHelper.StrToEnum_Upgrade(upgrades[i]);

        switch (type)
        {
            case TowerType.Archer:
                return new ArcherTower(id, position, upgrades_enum, strategy, RenderResourcesSingleton.ArcherTowerMesh, RenderResourcesSingleton.ArcherTowerMaterial);
            case TowerType.Cannon:
                return new CannonTower(id, position, upgrades_enum, strategy, RenderResourcesSingleton.CannonTowerMesh, RenderResourcesSingleton.CannonTowerMaterial);
            case TowerType.Ice:
                return new IceTower(id, position, upgrades_enum, strategy, RenderResourcesSingleton.IceTowerMesh, RenderResourcesSingleton.IceTowerMaterial);
        }

        return null;
    }
}
