using Unity.Mathematics;

internal class HealthRenderUnit : ITextRenderable
{
    const float SCALE = 0.25f;
    float3 _postition;
    quaternion _rotation;
    string _healthStr;

    internal HealthRenderUnit(float health, float3 position)
    {
        int healthCeiled = (int)math.ceil(health);

        _postition = position;
        _rotation = quaternion.Euler(new float3(45f, 0f, 0f));
        _healthStr = $"HP: {healthCeiled}";
    }

    public string GetText() => _healthStr;

    public void GetTRS(out float3 translation, out float scale, out quaternion rotation)
    {
        translation = _postition;
        scale = SCALE;
        rotation = _rotation;
    }
}

internal class IDRenderUnit : ITextRenderable
{
    const float SCALE = 0.25f;
    float3 _postition;
    quaternion _rotation;
    string _idStr;

    internal IDRenderUnit(string id, float3 position)
    {
        _postition = position;
        _rotation = quaternion.Euler(new float3(45f, 0f, 0f));
        _idStr = id;
    }

    public string GetText() => _idStr;

    public void GetTRS(out float3 translation, out float scale, out quaternion rotation)
    {
        translation = _postition;
        scale = SCALE;
        rotation = _rotation;
    }
}
