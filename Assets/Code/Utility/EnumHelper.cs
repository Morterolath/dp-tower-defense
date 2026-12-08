internal static class EnumHelper
{
    internal static EnemyType StrToEnum_Enemy(string str)
    {
        switch (str)
        {
            case "GOBLIN":
                return EnemyType.Goblin;
        }
        return default;
    }
    internal static GameState StrToEnum_GameState(string str)
    {
        switch (str)
        {
            case "WAVE_ACTIVE":
                return GameState.WaveActive;
            case "PREPARATION":
                return GameState.Preperation;
            case "GAME_OVER":
                return GameState.GameOver;
        }
        return default;
    }
    internal static TowerType StrToEnum_Tower(string str)
    {
        switch (str)
        {
            case "ARCHER":
                return TowerType.Archer;
        }
        return default;
    }
    internal static string EnumToStr_Tower(TowerType tower)
    {
        switch (tower)
        {
            case TowerType.Archer:
                return "ARCHER";
        }
        return null;
    }
}
