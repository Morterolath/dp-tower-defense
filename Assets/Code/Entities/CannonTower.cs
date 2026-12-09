using ManagedCollectionsExtended;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

internal class CannonTower : ITower
{
    const float SCALE = 1f;
    float3 _position;
    Mesh _mesh;
    Material _material;
    string _id;
    IDRenderUnit _idRenderUnit;
    List<UpgradeType> _upgrades;
    StrategyType _strategy;
    internal CannonTower(string id, float2 position, UpgradeType[] upgrades, StrategyType strategy, Mesh mesh, Material material)
    {
        _position = new float3(position.x, 0, position.y);
        _mesh = mesh;
        _material = material;
        _id = id;
        _idRenderUnit = new IDRenderUnit(id, new float3(position.x, 0f, position.y));
        _upgrades = new List<UpgradeType>(upgrades);
        _strategy = strategy;
    }
    public Material GetMaterial() => _material;

    public Mesh GetMesh() => _mesh;

    public void GetTRS(out float3 translation, out float3 scale, out quaternion rotation)
    {
        translation = _position;
        scale = SCALE;
        rotation = quaternion.identity;
    }

    int2 IGridWriter.GetGridPosition() => (int2)math.floor(new float2(_position.x, _position.z));

    TileState IGridWriter.GetTileStateToWrite() => TileState.Tower;
    string ITower.GetTowerId() => _id;
    IDRenderUnit ITower.GetIDRenderUnit() => _idRenderUnit;

    bool ITower.ContainsUpgrade(UpgradeType up) => _upgrades.Contains(up);
    StrategyType ITower.GetStrategy() => _strategy;
}
