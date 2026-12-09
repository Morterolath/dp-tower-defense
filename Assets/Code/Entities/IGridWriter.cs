using Unity.Mathematics;

internal interface IGridWriter
{
    internal int2 GetGridPosition();
    internal TileState GetTileStateToWrite();
}