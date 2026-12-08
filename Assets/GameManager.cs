using GraphicsHelper;
using ManagedCollectionsExtended;
using System.Collections;
using TMPro;
using Unity.Collections;
using Unity.Mathematics;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using static WebRequestHelper;

internal class GameManager : MonoBehaviour
{
    [SerializeField] float2 _worldSize;
    [SerializeField] Material _gridMat;
    [SerializeField] Mesh _goblinMesh;
    [SerializeField] Material _goblinMat;
    [SerializeField] Mesh _archerTowerMesh;
    [SerializeField] Material _archerTowerMat;
    [SerializeField] TMP_Text _text_baseHealth;
    [SerializeField] TMP_Text _text_gold;
    [SerializeField] TMP_Text _text_currentWave;
    [SerializeField] TMP_Text _text_gameOver;
    [SerializeField] Button _button_nextWave;
    World _world;
    ManagedList<IEnemy> _enemyBuffer = new ManagedList<IEnemy>();
    ManagedList<ITower> _towerBuffer = new ManagedList<ITower>();
    private void Awake()
    {
        GraphicsHelperTryInitializeProcedure.Run();
    }
    private void Start()
    {
        RenderResourcesSingleton.Init(_goblinMesh, _goblinMat, _archerTowerMesh, _archerTowerMat);

        InitializeGame();

        WebRequestHelper.SetTower(new float2(4, 5), TowerType.Archer);
    }
    private void Update()
    {
        WebRequestHelper.SetNextTick(Time.deltaTime, _enemyBuffer, _towerBuffer, out PlayerState playerState);

        if (playerState.GameState == GameState.GameOver)
        {
            GameUISingleton.EnableGameOverText();
            return;
        }
        else
        {
            GameUISingleton.DisableGameOverText();
        }

        if (GameUISingleton.NextWaveButtonPressed() & playerState.GameState == GameState.Preperation)
            WebRequestHelper.SetNextWave();

        _world.Update(_gridMat, _enemyBuffer.AsReadOnlySpan(), _towerBuffer.AsReadOnlySpan(), playerState);
    }

    void InitializeGame()
    {
        GameUISingleton.Init(_text_baseHealth, _text_gold, _text_currentWave, _text_gameOver, _button_nextWave);
        WebRequestHelper.InitializeGame(out GameInitData gameInitData);

        _world = new World(gameInitData, _worldSize);
    }
}
internal struct GameInitData
{
    public int GridWidth;
    public int GridHeight;
    public int2[] Waypoints;
    public int Gold;
    public int BaseHealth;
    public int CurrentWave;
    public int TotalWaves;
    public string GameState;
}
internal struct PlayerState
{
    internal int Gold;
    internal int BaseHealth;
    internal int WaveNum;
    internal GameState GameState;
}
internal enum GameState : byte
{
    WaveActive,
    Preperation,
    GameOver
}
internal class World
{
    int2 _worldGridSize;
    float _tileSize;
    float2 _worldStartPos;
    ManagedList<IEnemy> _enemyBuffer;
    ManagedList<ITower> _towerBuffer;
    internal World(GameInitData gameInitData, float2 worldMaxBounds)
    {
        _enemyBuffer = new ManagedList<IEnemy>();
        _towerBuffer = new ManagedList<ITower>();

        _worldGridSize = new int2(gameInitData.GridWidth, gameInitData.GridHeight);

        float tileSize_x = worldMaxBounds.x / gameInitData.GridWidth;
        float tileSize_y = worldMaxBounds.y / gameInitData.GridHeight;

        _tileSize = math.min(tileSize_x, tileSize_y);
        _worldStartPos = 0;

        GridRendererSingleton.Init(_worldStartPos, _tileSize, _worldGridSize);
        TextRendererSingleton.Init();
    }
    internal void Update(Material worldGridMaterial, ManagedList<IEnemy>.ReadOnlySpan enemyStateBuffer, ManagedList<ITower>.ReadOnlySpan towerStateBuffer,
        PlayerState playerState)
    {
        CollectionHelper.CopyToList(enemyStateBuffer, _enemyBuffer);
        CollectionHelper.CopyToList(towerStateBuffer, _towerBuffer);

        TextRendererSingleton.DestroyMeshesFromLastFrame();

        EnemyRenderer.Render(_enemyBuffer.AsReadOnlySpan(), _tileSize);
        TowerRenderer.Render(_towerBuffer.AsReadOnlySpan(), _tileSize);

        GridRendererSingleton.Render(worldGridMaterial);

        GameUISingleton.UpdateCurrentWave(playerState.WaveNum);
        GameUISingleton.UpdateGold(playerState.Gold);
        GameUISingleton.UpdateBaseHealth(playerState.BaseHealth);
    }
}
