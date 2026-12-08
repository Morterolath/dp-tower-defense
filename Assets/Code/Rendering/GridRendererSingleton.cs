using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

internal static class GridRendererSingleton
{
    static Mesh _mesh;
    internal static void Init(float2 gridStartPos, float tileSize, int2 gridSize)
    {
        _mesh = CreateMesh(tileSize, gridSize);
    }
    internal static void Render(Material material)
    {
        RenderParams rp = new RenderParams(material);
        rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        Graphics.RenderMesh(in rp, _mesh, 0, Matrix4x4.identity);
    }

    static Mesh CreateMesh(float tileSize, int2 gridSize)
    {
        int vertCnt_x = gridSize.x + 1;
        int vertCnt_y = gridSize.y + 1;

        List<Vector3> verts = new List<Vector3>();
        List<int> trigs = new List<int>();

        for(int i = 0; i < vertCnt_x; i++)
        {
            int vertStart = verts.Count;

            verts.Add(new Vector3(i * tileSize, 0.01f, 0));
            verts.Add(new Vector3(i * tileSize, 0.01f, tileSize * gridSize.y));

            trigs.Add(vertStart);
            trigs.Add(vertStart + 1);
        }

        for(int i = 0; i < vertCnt_y; i++)
        {
            int vertStart = verts.Count;

            verts.Add(new Vector3(0, 0.01f, i * tileSize));
            verts.Add(new Vector3(tileSize * gridSize.x, 0.01f, i * tileSize));

            trigs.Add(vertStart);
            trigs.Add(vertStart + 1);
        }

        Mesh mesh = new Mesh();
        mesh.SetVertices(verts);
        mesh.SetIndices(trigs, MeshTopology.Lines, 0);

        return mesh;
    }
}
