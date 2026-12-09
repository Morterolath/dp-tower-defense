using ManagedCollectionsExtended;

internal class GridWriterSingleton
{
    ManagedList<IGridWriter> _gridWriters;
    static GridWriterSingleton _singleton;

    GridWriterSingleton()
    {
        _gridWriters = new ManagedList<IGridWriter>();
    }
    internal static GridWriterSingleton GetSingleton()
    {
        if (_singleton == null)
            _singleton = new GridWriterSingleton();
        return _singleton;
    }
    internal void Add(IGridWriter writer)
    {
        _gridWriters.Add(writer);
    }
    internal void WriteToGridAndReset(FieldGrid grid)
    {
        for(int i = 0; i < _gridWriters.Length; i++)
        {
            grid.WriteTile(_gridWriters[i].GetGridPosition(), _gridWriters[i].GetTileStateToWrite());
        }
        _gridWriters.Clear();
    }
}
