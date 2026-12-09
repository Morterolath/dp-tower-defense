using Unity.Mathematics;
using UnityEngine;

internal interface IRenderable
{
    public void GetTRS(out float3 translation, out float3 scale, out quaternion rotation);
    public Mesh GetMesh();
    public Material GetMaterial();
}