using Unity.Mathematics;

internal static class RoadFactory
{
    internal static Road CreateRoat(int2 roadGridPositon)
    {
        return new Road(roadGridPositon, RenderResourcesSingleton.RoadMesh, RenderResourcesSingleton.RoadMaterial);
    }
}