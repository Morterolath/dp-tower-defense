using Unity.Mathematics;

internal interface ITextRenderable
{
    public void GetTRS(out float3 translation, out float scale, out quaternion rotation);
    public string GetText();
}
