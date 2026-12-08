using GraphicsHelper;
using ManagedCollectionsExtended;
using Unity.Mathematics;
using UnityEngine;

internal static class TextRendererSingleton
{
    static Material _textMat;
    static ManagedList<Mesh> _meshesToDestroy = new ManagedList<Mesh>();
    
    internal static void Init()
    {
        _textMat = MaterialHelper.CreateTextOverlayMaterial();
    }
    internal static void DestroyMeshesFromLastFrame()
    {
        for (int i = 0; i < _meshesToDestroy.Length; i++)
            Mesh.Destroy(_meshesToDestroy[i]);
    }
    internal static void Render(ITextRenderable renderable, float gridTileSize)
    {
        Mesh mesh = TextHelper.CreateMesh(renderable.GetText());
        renderable.GetTRS(out float3 translation, out float scale, out quaternion rotation);

        translation.x = translation.x * gridTileSize + gridTileSize / 2;
        translation.y = translation.y * gridTileSize;
        translation.z = translation.z * gridTileSize + gridTileSize / 2;
        scale *= gridTileSize;

        RenderParams rp = new RenderParams(_textMat);
        rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        Graphics.RenderMesh(in rp, mesh, 0, Matrix4x4.TRS(translation, rotation, Vector3.one * scale));

        _meshesToDestroy.Add(mesh);
    }
}
