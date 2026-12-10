using ManagedCollectionsExtended;
using Unity.Mathematics;
using UnityEngine;

internal class World
{
    FieldGrid _grid;
    ManagedList<IEnemy> _enemyBuffer;
    ManagedList<ITower> _towerBuffer;
    ManagedList<IProjectile> _projBuffer;
    ManagedList<Road> _roads;
    internal World(GameInitData gameInitData, float2 worldMaxBounds)
    {
        _enemyBuffer = new ManagedList<IEnemy>();
        _towerBuffer = new ManagedList<ITower>();
        _projBuffer = new ManagedList<IProjectile>();
        _roads = new ManagedList<Road>();

        int2 worldGridSize = new int2(gameInitData.GridWidth, gameInitData.GridHeight);

        float tileSize_x = worldMaxBounds.x / gameInitData.GridWidth;
        float tileSize_y = worldMaxBounds.y / gameInitData.GridHeight;

        float tileSize = math.min(tileSize_x, tileSize_y);

        TurnWaypointsToRoads(gameInitData.Waypoints, _roads);

        ManagedList<IGridWriter> gridWriters = new ManagedList<IGridWriter>();
        for (int i = 0; i < _roads.Length; i++)
            gridWriters.Add(_roads[i]);

        _grid = new FieldGrid(worldGridSize, tileSize, gridWriters.AsReadOnlySpan());

        GridRendererSingleton.Init(_grid);
        TextRendererSingleton.Init();
    }
    internal void Update(Material worldGridMaterial, ManagedList<IEnemy>.ReadOnlySpan enemyStateBuffer, ManagedList<ITower>.ReadOnlySpan towerStateBuffer,
        ManagedList<IProjectile>.ReadOnlySpan projectileStateBuffer, PlayerState playerState)
    {
        CollectionHelper.CopyToList(enemyStateBuffer, _enemyBuffer);
        CollectionHelper.CopyToList(towerStateBuffer, _towerBuffer);
        CollectionHelper.CopyToList(projectileStateBuffer, _projBuffer);

        SubmitTowersToGridWriter.Run(towerStateBuffer);
        GridWriterSingleton.GetSingleton().WriteToGridAndReset(_grid);

        PlayerControllerSingleton.GetSingleton().UpdateController(_grid, _towerBuffer.AsReadOnlySpan());

        TextRendererSingleton.DestroyMeshesFromLastFrame();

        EnemyRenderer.Render(_enemyBuffer.AsReadOnlySpan(), _grid.GetTileSize());
        TowerRenderer.Render(_towerBuffer.AsReadOnlySpan(), _grid.GetTileSize());
        ProjectileRenderer.Render(_projBuffer.AsReadOnlySpan(), _grid.GetTileSize());
        RoadRenderer.Render(_roads.AsReadOnlySpan(), _grid.GetTileSize());
        PlayerControlRenderer.Render(_grid.GetTileSize());

        GridRendererSingleton.Render(_grid, worldGridMaterial);

        GameUISingleton.UpdateCurrentWave(playerState.WaveNum);
        GameUISingleton.UpdateGold(playerState.Gold);
        GameUISingleton.UpdateBaseHealth(playerState.BaseHealth);
    }
    static void TurnWaypointsToRoads(int2[] waypoints, ManagedList<Road> roads_out)
    {
        roads_out.Clear();

        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            int2 roadStaret = waypoints[i];
            int2 roadEnd = waypoints[i + 1];

            int2 min = math.min(roadStaret, roadEnd);
            int2 max = math.max(roadStaret, roadEnd);

            for (int y = min.y; y <= max.y; y++)
            {
                for (int x = min.x; x <= max.x; x++)
                {
                    int2 road_2d = new int2(x, y);
                    roads_out.Add(RoadFactory.CreateRoat(road_2d));
                }
            }
        }
    }
}
