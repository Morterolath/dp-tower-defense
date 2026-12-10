using GraphicsHelper;
using ManagedCollectionsExtended;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using Unity.Mathematics;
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
    [SerializeField] Mesh _armoredMesh;
    [SerializeField] Material _armoredMat;
    [SerializeField] Mesh _bossMesh;
    [SerializeField] Material _bossMat;
    [SerializeField] Mesh _archerTowerMesh;
    [SerializeField] Material _archerTowerMat;
    [SerializeField] Mesh _cannonTowerMesh;
    [SerializeField] Material _cannonTowerMat;
    [SerializeField] Mesh _iceTowerMesh;
    [SerializeField] Material _iceTowerMat;
    [SerializeField] Material _towerBuildVfxMat;
    [SerializeField] Mesh _towerBuildVfxMesh;
    [SerializeField] Material _roadMat;
    [SerializeField] Mesh _roadMesh;
    [SerializeField] Material _projMat;
    [SerializeField] Mesh _projMesh;
    [SerializeField] TMP_Text _text_baseHealth;
    [SerializeField] TMP_Text _text_gold;
    [SerializeField] TMP_Text _text_currentWave;
    [SerializeField] TMP_Text _text_gameOver;
    [SerializeField] TMP_Text _text_victory;
    [SerializeField] Button _button_nextWave;
    [SerializeField] Button _button_buildArcherTower;
    [SerializeField] Button _button_buildCannonTower;
    [SerializeField] Button _button_buildIceTower;
    [SerializeField] Button _button_up_poison;
    [SerializeField] Button _button_up_double;
    [SerializeField] Button _button_up_range;
    [SerializeField] Button _button_str_nearest;
    [SerializeField] Button _button_str_lowest;
    [SerializeField] Button _button_str_fastest;
    [SerializeField] TMP_InputField _input_towerId;
    World _world;
    ManagedList<IEnemy> _enemyBuffer = new ManagedList<IEnemy>();
    ManagedList<ITower> _towerBuffer = new ManagedList<ITower>();
    ManagedList<IProjectile> _projBuffer = new ManagedList<IProjectile>();
    private void Awake()
    {
        GraphicsHelperTryInitializeProcedure.Run();
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 165;
    }
    private void Start()
    {
        RenderResourcesSingleton.Init(_goblinMesh, _goblinMat, _armoredMesh, _armoredMat, _bossMesh, _bossMat, 
            _archerTowerMesh, _archerTowerMat, _cannonTowerMesh, _cannonTowerMat, _iceTowerMesh, _iceTowerMat, _towerBuildVfxMesh, _towerBuildVfxMat, 
            _roadMesh, _roadMat, _projMesh, _projMat);

        InitializeGame();
    }
    private void Update()
    {
        WebRequestHelper.SetNextTick(Time.deltaTime, _enemyBuffer, _towerBuffer, _projBuffer, out PlayerState playerState);

        if (playerState.GameState == GameState.GameOver)
        {
            GameUISingleton.EnableGameOverText();
            return;
        }
        else
        {
            GameUISingleton.DisableGameOverText();
        }

        if (playerState.GameState == GameState.Victory)
        {
            GameUISingleton.EnableVictoryText();
            return;
        }
        else
        {
            GameUISingleton.DisableVictoryText();
        }

        if (GameUISingleton.NextWaveButtonPressed())
            WebRequestHelper.SetNextWave();

        _world.Update(_gridMat, _enemyBuffer.AsReadOnlySpan(), _towerBuffer.AsReadOnlySpan(), _projBuffer.AsReadOnlySpan(), playerState);

        if (PlayerControllerSingleton.GetSingleton().ShouldBuildTower(out int2 towerGridPositionToBuild, out TowerType towerType))
            WebRequestHelper.SetTower(towerGridPositionToBuild, towerType);

        if (PlayerControllerSingleton.GetSingleton().ShouldUpgradeTower(out string towerId, out UpgradeType upType))
            WebRequestHelper.SetUpgrade(towerId, upType);

        if (PlayerControllerSingleton.GetSingleton().ShouldSetTowerStrategy(out towerId, out StrategyType strType))
            WebRequestHelper.SetStrategy(towerId, strType);
    }

    void InitializeGame()
    {
        GameUISingleton.Init(_text_baseHealth, _text_gold, _text_currentWave, _text_gameOver, _text_victory, _button_nextWave, _button_buildArcherTower,
            _button_buildCannonTower, _button_buildIceTower,_button_up_poison, _button_up_double, _button_up_range, _button_str_nearest, _button_str_lowest,
            _button_str_fastest, _input_towerId);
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
    GameOver,
    Victory
}
