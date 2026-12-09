using Unity.Mathematics;
using UnityEngine;

internal class Road : IRenderable, IGridWriter
{
    static readonly float3 SCALE = new float3(1f, 0.05f, 1f);
    Mesh _mesh;
    Material _material;
    int2 _gridPosition;
    internal Road(int2 gridPosition, Mesh mesh, Material material)
    {
        _gridPosition = gridPosition;
        _mesh = mesh;
        _material = material;
    }
    internal int2 GetGridPosition() => _gridPosition;

    public Material GetMaterial() => _material;

    public Mesh GetMesh() => _mesh;

    public void GetTRS(out float3 translation, out float3 scale, out quaternion rotation)
    {
        translation = new float3(_gridPosition.x, 0f, _gridPosition.y);
        scale = SCALE;
        rotation = Quaternion.identity;
    }

    int2 IGridWriter.GetGridPosition() => _gridPosition;

    TileState IGridWriter.GetTileStateToWrite() => TileState.Road;
}
