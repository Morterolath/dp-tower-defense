using Assets.VisualDebugHelper.Internal;
using Unity.Mathematics;
using UnityEngine;

namespace GraphicsHelper
{
    public static class TextHelper
    {
        public static Mesh CreateMesh(string text)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            int charCount = text.Length;

            Vector3[] vertBuffer = new Vector3[charCount * 4];
            int[] indexBuffer = new int[charCount * 2 * 3];
            Vector2[] uvBuffer = new Vector2[charCount * 4];

            float v_bl_x = 0f;
            float v_bl_y = 0f;
            for (int i = 0; i < charCount; i++)
            {
                char c = text[i];
                if (c == '\n')
                {
                    v_bl_y -= 1;
                    v_bl_x = 0;
                    continue;
                }
                int tableIndex = GlyphHelper.GetGlyphIndex((byte)c);
                GlyphData.Vertex glyph = GlyphHelperData.GLYPH_TABLE[tableIndex].Vert;
                float2 size = glyph.Size_Normalized;
                float2 hBearing = glyph.HorizontalBearing_Normalized;
                float hAdvance = glyph.HorizontalAdvance_Normalized;

                Vector3 bl = new Vector3(v_bl_x + hBearing.x, v_bl_y + hBearing.y - size.y, 0);
                Vector3 tl = bl + new Vector3(0, size.y, 0);
                Vector3 tr = bl + new Vector3(size.x, size.y, 0);
                Vector3 br = bl + new Vector3(size.x, 0, 0);

                vertBuffer[i * 4] = bl;
                vertBuffer[i * 4 + 1] = tl;
                vertBuffer[i * 4 + 2] = tr;
                vertBuffer[i * 4 + 3] = br;

                v_bl_x += hAdvance;
            }

            for (int i = 0; i < charCount; i++)
            {
                indexBuffer[i * 6] = i * 4;
                indexBuffer[i * 6 + 1] = i * 4 + 1;
                indexBuffer[i * 6 + 2] = i * 4 + 2;
                indexBuffer[i * 6 + 3] = i * 4;
                indexBuffer[i * 6 + 4] = i * 4 + 2;
                indexBuffer[i * 6 + 5] = i * 4 + 3;
            }

            for (int i = 0; i < charCount; i++)
            {
                char c = text[i];
                if (c == '\n')
                {
                    continue;
                }
                int tableIndex = GlyphHelper.GetGlyphIndex((byte)c);
                uvBuffer[i * 4] = GlyphHelperData.GLYPH_TABLE[tableIndex].Text.Bl_Normlized;
                uvBuffer[i * 4 + 1] = GlyphHelperData.GLYPH_TABLE[tableIndex].Text.Tl_Normlized;
                uvBuffer[i * 4 + 2] = GlyphHelperData.GLYPH_TABLE[tableIndex].Text.Tr_Normlized;
                uvBuffer[i * 4 + 3] = GlyphHelperData.GLYPH_TABLE[tableIndex].Text.Br_Normlized;
            }

            Mesh mesh = new Mesh();
            mesh.vertices = vertBuffer;
            mesh.triangles = indexBuffer;
            mesh.uv = uvBuffer;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
