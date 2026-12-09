using ManagedCollectionsExtended;
using System;
using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

internal class PlayerControllerSingleton
{
    static PlayerControllerSingleton _singleton;
    bool _towerBuilding;
    int2 _mouseGridPosition;
    TowerType _towerType;
    ITower _pickedTower;
    internal PlayerControllerSingleton()
    {
        _towerType = default;
        _towerBuilding = false;
        _mouseGridPosition = 0;
        _pickedTower = null;
    }
    internal static PlayerControllerSingleton GetSingleton()
    {
        if (_singleton == null)
            _singleton = new PlayerControllerSingleton();
        return _singleton;
    }
    internal void UpdateController(FieldGrid grid, ManagedList<ITower>.ReadOnlySpan towers)
    {
        float gridTileSize = grid.GetTileSize();
        int2 gridSize = grid.GetGridSize();

        if (GameUISingleton.BuildArcherTowerButtonPressed())
        {
            _towerType = TowerType.Archer;
            _towerBuilding = true;
        }

        if (GameUISingleton.BuildCannonTowerButtonPressed())
        {
            _towerType = TowerType.Cannon;
            _towerBuilding = true;
        }

        if (GameUISingleton.BuildIceTowerButtonPressed())
        {
            _towerType = TowerType.Ice;
            _towerBuilding = true;
        }

        if(Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit rayHit, float.MaxValue))
        {
            float3 hitPoint = rayHit.point;
            float2 hitPoint_2 = new float2(hitPoint.x, hitPoint.z);
            int2 gridPoint = (int2)math.floor(hitPoint_2 / gridTileSize);
            gridPoint = math.min(gridPoint, gridSize - 1);
            gridPoint = math.max(gridPoint, 0);
            _mouseGridPosition = gridPoint;
        }

        _pickedTower = null;
        for (int i = 0; i < towers.Length; i++)
        {
            if (towers[i].GetTowerId() == GameUISingleton.GetTowerID())
            {
                _pickedTower = towers[i];
            }
        }
    }
    internal bool ShouldBuildTower(out int2 towerGridPosition, out TowerType towerType)
    {
        towerGridPosition = _mouseGridPosition;
        towerType = _towerType;

        if (_towerBuilding & Input.GetKeyDown(KeyCode.Mouse0))
        {
            _towerBuilding = false;
            return true;
        }

        return false;
    }
    internal bool ShouldUpgradeTower(out string towerID, out UpgradeType upType)
    {
        towerID = GameUISingleton.GetTowerID();
        upType = default;

        bool upPoison = GameUISingleton.UpPoisonButtonPressed();
        bool upDouble = GameUISingleton.UpDoubleButtonPressed();
        bool upRange = GameUISingleton.UpRangeButtonPressed();

        if(upPoison)
        {
            upType = UpgradeType.PoisonArrow;
            return true;
        }

        if(upDouble)
        {
            upType = UpgradeType.DoubleShot;
            return true;
        }

        if(upRange)
        {
            upType = UpgradeType.RangeBoost;
            return true;
        }

        return false;
    }
    internal bool ShouldSetTowerStrategy(out string towerID, out StrategyType strType)
    {
        towerID = GameUISingleton.GetTowerID();
        strType = default;

        bool strNearest = GameUISingleton.StrNearestButtonPressed();
        bool strLowest = GameUISingleton.StrLowestButtonPressed();
        bool strFastest = GameUISingleton.StrFastestButtonPressed();

        if(strNearest)
        {
            strType = StrategyType.Nearest;
            return true;
        }

        if(strLowest)
        {
            strType = StrategyType.Lowest;
            return true;
        }

        if(strFastest)
        {
            strType = StrategyType.Fastest;
            return true;
        }

        return false;
    }
    internal bool TryGetVfxForRendering(out IRenderable renderable)
    {
        renderable = _towerBuilding ? TowerPlacementVfx.GetSingleton(_mouseGridPosition) : null;
        return _towerBuilding;
    }
}
internal static class PlayerControlRenderer
{
    internal static void Render(float gridTileSize)
    {
        PlayerControllerSingleton controller = PlayerControllerSingleton.GetSingleton();

        if (controller.TryGetVfxForRendering(out IRenderable renderable))
            EntityRenderer.Render(renderable, gridTileSize);
    }
}
internal class TowerPlacementVfx : IRenderable
{
    const float SCALE = 1f;
    int2 _gridTile;
    Mesh _mesh;
    Material _material;
    static TowerPlacementVfx _singleton;
    internal TowerPlacementVfx()
    {
        _gridTile = 0;
        _mesh = RenderResourcesSingleton.TowerPlacementVfxMesh;
        _material = RenderResourcesSingleton.TowerPlacementVfxMaterial;
    }
    internal static TowerPlacementVfx GetSingleton(int2 gridTile)
    {
        if(_singleton == null)
            _singleton = new TowerPlacementVfx();
        
        _singleton._gridTile = gridTile;
        return _singleton;
    }

    public Material GetMaterial() => _material;
    public Mesh GetMesh() => _mesh;

    public void GetTRS(out float3 translation, out float3 scale, out quaternion rotation)
    {
        translation = new float3(_gridTile.x, 0, _gridTile.y);
        scale = SCALE;
        rotation = quaternion.identity;
    }
}