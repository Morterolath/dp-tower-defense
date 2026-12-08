using Unity.Mathematics;
using UnityEngine;

internal class ArcherTower : ITower
{
    const float SCALE = 1f;
    float3 _position;
    Mesh _mesh;
    Material _material;
    internal ArcherTower(float2 position, Mesh mesh, Material material)
    {
        _position = new float3(position.x, 0, position.y);
        _mesh = mesh;
        _material = material;
    }
    public Material GetMaterial() => _material;

    public Mesh GetMesh() => _mesh;

    public void GetTRS(out float3 translation, out float scale, out quaternion rotation)
    {
        translation = _position;
        scale = SCALE;
        rotation = quaternion.identity;
    }
}
