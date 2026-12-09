using Unity.Mathematics;
using UnityEngine;

internal static class EntityRenderer
{
    internal static void Render(IRenderable renderable, float gridTileSize)
    {
        Mesh mesh = renderable.GetMesh();
        Material mat = renderable.GetMaterial();
        renderable.GetTRS(out float3 translation, out float3 scale, out quaternion rotation);

        translation.x = translation.x * gridTileSize + gridTileSize / 2;
        translation.y = translation.y * gridTileSize;
        translation.z = translation.z * gridTileSize + gridTileSize / 2;
        scale *= gridTileSize;

        RenderParams rp = new RenderParams(mat);
        rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;

        Graphics.RenderMesh(in rp, mesh, 0, Matrix4x4.TRS(translation, rotation, Vector3.one * scale));
    }
}
