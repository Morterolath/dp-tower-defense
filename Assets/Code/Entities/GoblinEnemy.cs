using Unity.Mathematics;
using UnityEngine;

internal class GoblinEnemy : IEnemy
{
    const float SCALE = 0.25f;
    float3 _position;
    Mesh _mesh;
    Material _material;
    HealthRenderUnit _healthRenderUnit;
    internal GoblinEnemy(float health ,float2 position, Mesh mesh, Material material)
    {
        _position = new float3(position.x, 0, position.y);
        _mesh = mesh;
        _material = material;
        _healthRenderUnit = new HealthRenderUnit(health, _position + new float3(0, 1f, 0));
    }
    public Material GetMaterial() => _material;

    public Mesh GetMesh() => _mesh;

    public void GetTRS(out float3 translation, out float3 scale, out quaternion rotation)
    {
        translation = _position;
        scale = SCALE;
        rotation = quaternion.identity;
    }
    public ITextRenderable GetHealthRenderUnit() => _healthRenderUnit;
}
