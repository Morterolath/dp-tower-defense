using ManagedCollectionsExtended;
using Unity.Mathematics;

internal class FieldGrid
{
    float3 _gridStartPos;
    int2 _gridSize;
    float _tileSize;
    TileState[] _grid;

    internal FieldGrid(int2 gridSize, float tileSize, ManagedList<IGridWriter>.ReadOnlySpan gridWriters)
    {
        _gridStartPos = new float3(0, 0.01f, 0);
        _gridSize = gridSize;
        _tileSize = tileSize;
        _grid = new TileState[gridSize.y * gridSize.x];

        for(int i = 0; i < gridWriters.Length; i++)
        {
            int2 gridIndex = gridWriters[i].GetGridPosition();
            int road_1d = gridIndex.y * gridSize.x + gridIndex.x;
            _grid[road_1d] = gridWriters[i].GetTileStateToWrite();
        }
    }
    internal float3 GetGridStartPos() => _gridStartPos;
    internal float2 GetGridStartPos2d() => new float2(_gridStartPos.x, _gridStartPos.z);
    internal int2 GetGridSize() => _gridSize;
    internal float GetTileSize() => _tileSize;
    internal TileState ReadTile(int2 tileIndex)
    {
        return _grid[tileIndex.y * _gridSize.x + tileIndex.x];
    }
    internal void WriteTile(int2 tileIndex, TileState state)
    {
        _grid[tileIndex.y * _gridSize.x + tileIndex.x] = state;
    }
}
