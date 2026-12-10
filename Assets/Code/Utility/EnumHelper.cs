internal static class EnumHelper
{
    internal static EnemyType StrToEnum_Enemy(string str)
    {
        switch (str)
        {
            case "GOBLIN":
                return EnemyType.Goblin;
            case "ARMORED":
                return EnemyType.Armored;
            case "BOSS":
                return EnemyType.Boss;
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
            case "VICTORY":
                return GameState.Victory;
        }
        return default;
    }
    internal static TowerType StrToEnum_Tower(string str)
    {
        switch (str)
        {
            case "ARCHER":
                return TowerType.Archer;
            case "CANNON":
                return TowerType.Cannon;
            case "ICE":
                return TowerType.Ice;
        }
        return default;
    }
    internal static ProjectileType StrToEnum_Projectile(string str)
    {
        switch (str)
        {
        }
        return default;
    }
    internal static string EnumToStr_Tower(TowerType tower)
    {
        switch (tower)
        {
            case TowerType.Archer:
                return "ARCHER";
            case TowerType.Cannon:
                return "CANNON";
            case TowerType.Ice:
                return "ICE";
        }
        return null;
    }
    internal static string EnumToStr_Upgrade(UpgradeType up)
    {
        switch (up)
        {
            case UpgradeType.PoisonArrow:
                return "POISON_ARROW";
            case UpgradeType.DoubleShot:
                return "DOUBLE_SHOT";
            case UpgradeType.RangeBoost:
                return "RANGE_BOOST";
        }
        return null;
    }
    internal static UpgradeType StrToEnum_Upgrade(string up)
    {
        switch (up)
        {
            case "POISON_ARROW":
                return UpgradeType.PoisonArrow;
            case "DOUBLE_SHOT":
                return UpgradeType.DoubleShot;
            case "RANGE_BOOST":
                return UpgradeType.RangeBoost;
        }
        return default;
    }
    internal static string EnumToStr_Strategy(StrategyType str)
    {
        switch (str)
        {
            case StrategyType.Nearest:
                return "NEAREST";
            case StrategyType.Lowest:
                return "LOWEST_HP";
            case StrategyType.Fastest:
                return "FASTEST";
        }
        return null;
    }
    internal static StrategyType StrToEnum_Strategy(string str)
    {
        switch (str)
        {
            case "NEAREST":
                return StrategyType.Nearest;
            case "LOWEST_HP":
                return StrategyType.Lowest;
            case "FASTEST":
                return StrategyType.Fastest;
        }
        return default;
    }
}
