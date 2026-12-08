using ManagedCollectionsExtended;
using System;
using System.Net.Http;
using Unity.Mathematics;
using UnityEngine;

internal static class WebRequestHelper
{
    static readonly HttpClient Client = new HttpClient();
    const string BaseUrl = "http://localhost:8080";
    internal static void InitializeGame(out GameInitData gameInitData)
    {
        HttpResponseMessage response = Client.PostAsync(
            $"{BaseUrl}/api/game/init",
            null
        ).GetAwaiter().GetResult();

        response.EnsureSuccessStatusCode();

        string response_json = response.Content.ReadAsStringAsync()
            .GetAwaiter().GetResult();

        GameInitResponse response_obj = JsonUtility.FromJson<GameInitResponse>(response_json);

        UnityEngine.Debug.Log($"init\n{JsonUtility.ToJson(response_obj)}");

        int2[] waypoints = new int2[response_obj.waypoints.Length];
        for (int i = 0; i < response_obj.waypoints.Length; i++)
            waypoints[i] = new int2(response_obj.waypoints[i].x, response_obj.waypoints[i].y);

        gameInitData = new GameInitData
        {
            GridHeight = response_obj.gridHeight,
            GridWidth = response_obj.gridWidth,
            Waypoints = waypoints,
            Gold = response_obj.gold,
            BaseHealth = response_obj.baseHealth,
            CurrentWave = response_obj.currentWave,
            TotalWaves = response_obj.totalWaves,
            GameState = response_obj.gameState,
        };
    }
    internal static void GetGameState()
    {
        HttpResponseMessage response = Client.GetAsync(
            $"{BaseUrl}/api/game/state"
        ).GetAwaiter().GetResult();

        response.EnsureSuccessStatusCode();

        string response_json = response.Content.ReadAsStringAsync()
            .GetAwaiter().GetResult();

        GameStateResponse response_obj = JsonUtility.FromJson<GameStateResponse>(response_json);
        UnityEngine.Debug.Log($"state\n{JsonUtility.ToJson(response_obj)}");
    }
    internal static void SetNextWave()
    {
        HttpResponseMessage response = Client.PostAsync(
            $"{BaseUrl}/api/waves/next",
            null
        ).GetAwaiter().GetResult();


        string response_json = response.Content.ReadAsStringAsync()
            .GetAwaiter().GetResult();

        UnityEngine.Debug.Log(response_json);

        response.EnsureSuccessStatusCode();
        NextWaveResponse response_obj = JsonUtility.FromJson<NextWaveResponse>(response_json);
        UnityEngine.Debug.Log($"next wave\n{JsonUtility.ToJson(response_obj)}");
    }
    internal static void SetNextTick(float deltaTime, ManagedList<IEnemy> enemies_out, ManagedList<ITower> towers_out, out PlayerState playerState)
    {
        enemies_out.Clear();
        towers_out.Clear();

        TickInput input = new TickInput { deltaTime = deltaTime };

        HttpContent httpContent = new StringContent(JsonUtility.ToJson(input), System.Text.Encoding.UTF8, "application/json");

        HttpResponseMessage response = Client.PostAsync(
            $"{BaseUrl}/api/game/tick",
            httpContent
        ).GetAwaiter().GetResult();

        response.EnsureSuccessStatusCode();

        string response_json = response.Content.ReadAsStringAsync()
            .GetAwaiter().GetResult();

        TickResponse response_obj = JsonUtility.FromJson<TickResponse>(response_json);
        
        UnityEngine.Debug.Log($"next tick\n{JsonUtility.ToJson(response_obj)}");

        for(int i = 0; i < response_obj.enemies.Length; i++)
        {
            EnemyJsonData enemyData_json = response_obj.enemies[i];

            float2 enemyPos = new float2((float)enemyData_json.x, (float)enemyData_json.y);

            IEnemy enemy = EnemyFactory.CreateEnemy(EnumHelper.StrToEnum_Enemy(enemyData_json.type), enemyPos, (float)enemyData_json.hp);
            enemies_out.Add(enemy);
        }

        for(int i = 0; i < response_obj.towers.Length; i++)
        {
            TowerJsonData towerData_json = response_obj.towers[i];

            float2 towerPos = new float2((float)towerData_json.x, (float)towerData_json.y);

            ITower tower = TowerFactory.CreateTower(EnumHelper.StrToEnum_Tower(towerData_json.type), towerPos);
            towers_out.Add(tower);
        }

        playerState = new PlayerState
        {
            BaseHealth = response_obj.baseHealth,
            Gold = response_obj.gold,
            WaveNum = response_obj.waveNumber,
            GameState = EnumHelper.StrToEnum_GameState(response_obj.gameState),
        };
    }
    internal static void SetTower(float2 position, TowerType towerType)
    {
        TowerInput input = new TowerInput
        {
            type = EnumHelper.EnumToStr_Tower(towerType),
            x = position.x,
            y = position.y,
        };

        HttpContent httpContent = new StringContent(JsonUtility.ToJson(input), System.Text.Encoding.UTF8, "application/json");

        HttpResponseMessage response = Client.PostAsync(
            $"{BaseUrl}/api/towers",
            httpContent
        ).GetAwaiter().GetResult();

        response.EnsureSuccessStatusCode();
    }
    [Serializable]
    class GameInitResponse
    {
        public int gridWidth;
        public int gridHeight;
        public WaypointJsonData[] waypoints;
        public int gold;
        public int baseHealth;
        public int currentWave;
        public int totalWaves;
        public string gameState;
    }
    [Serializable]
    class GameStateResponse
    {
        public TowerJsonData[] towers;
        public EnemyJsonData[] enemies;
        public int gold;
        public int baseHealth;
        public int waveNumber;
        public string gameState;
    }
    [Serializable]
    class NextWaveResponse
    {
        public TowerJsonData[] towers;
        public EnemyJsonData[] enemies;
        public int gold;
        public int baseHealth;
        public int waveNumber;
        public string gameState;
    }
    [Serializable]
    class TickResponse
    {
        public TowerJsonData[] towers;
        public EnemyJsonData[] enemies;
        public int gold;
        public int baseHealth;
        public int waveNumber;
        public string gameState;
    }
    [Serializable]
    class TickInput
    {
        public double deltaTime;
    }
    [Serializable]
    class TowerInput
    {
        public string type;
        public double x;
        public double y;
    }
    [Serializable]
    class WaypointJsonData
    {
        public int x;
        public int y;
    }
    [Serializable]
    class TowerJsonData
    {
        public string id;
        public string type;
        public double x;
        public double y;
        public double range;
        public string strategy;
        public string[] upgrades;
    }
    [Serializable]
    class EnemyJsonData
    {
        public string id;
        public string type;
        public string state;
        public string color;
        public double x;
        public double y;
        public double hp;
        public double maxHp;
    }
}
