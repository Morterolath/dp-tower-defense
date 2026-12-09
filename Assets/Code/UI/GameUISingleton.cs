using TMPro;
using UnityEngine.UI;

internal static class GameUISingleton
{
    static TMP_Text _text_baseHealth;
    static TMP_Text _text_gold;
    static TMP_Text _text_currentWave;
    static TMP_Text _text_gameOver;
    static TMP_Text _text_victory;
    static Button _button_nextWave;
    static Button _button_buildArcherTower;
    static Button _button_buildCannonTower;
    static Button _button_buildIceTower;
    static Button _button_up_poison;
    static Button _button_up_double;
    static Button _button_up_range;
    static Button _button_str_nearest;
    static Button _button_str_lowest;
    static Button _button_str_fastest;
    static TMP_InputField _input_towerId;
    static bool _nextWaveButtonPressed;
    static bool _buildArcherTowerButtonPressed;
    static bool _buildCannonTowerButtonPressed;
    static bool _buildIceTowerButtonPressed;
    static bool _up_positon_pressed;
    static bool _up_double_pressed;
    static bool _up_range_pressed;
    static bool _str_nearest_pressed;
    static bool _str_lowest_pressed;
    static bool _str_fastest_pressed;
    internal static void Init(TMP_Text text_baseHealth, TMP_Text text_gold, TMP_Text text_currentWave, TMP_Text text_gameOver, TMP_Text text_victory, 
        Button button_nextWave, Button button_buildArcherTower, Button button_buildCannonTower, Button button_buildIceTower, 
        Button button_up_poison, Button button_up_double, Button button_up_range, Button button_str_nearest, Button button_str_lowest, Button button_str_fastest, 
        TMP_InputField input_towerId)
    {
        _text_baseHealth = text_baseHealth;
        _text_gold = text_gold;
        _text_currentWave = text_currentWave;
        _text_gameOver = text_gameOver;
        _text_victory = text_victory;
        _button_nextWave = button_nextWave;
        _button_buildArcherTower = button_buildArcherTower;
        _button_buildCannonTower = button_buildCannonTower;
        _button_buildIceTower = button_buildIceTower;
        _button_up_poison = button_up_poison;
        _button_up_double = button_up_double;
        _button_up_range = button_up_range;
        _button_str_nearest = button_str_nearest;
        _button_str_lowest = button_str_lowest;
        _button_str_fastest = button_str_fastest;
        _input_towerId = input_towerId;

        _button_nextWave.onClick.AddListener(() => _nextWaveButtonPressed = true);
        _button_buildArcherTower.onClick.AddListener(() => _buildArcherTowerButtonPressed = true);
        _button_buildCannonTower.onClick.AddListener(() => _buildCannonTowerButtonPressed = true);
        _button_buildIceTower.onClick.AddListener(() => _buildIceTowerButtonPressed = true);

        _button_up_poison.onClick.AddListener(() => _up_positon_pressed = true);
        _button_up_double.onClick.AddListener(() => _up_double_pressed = true);
        _button_up_range.onClick.AddListener(() => _up_range_pressed = true);

        _button_str_nearest.onClick.AddListener(() => _str_nearest_pressed = true);
        _button_str_lowest.onClick.AddListener(() => _str_lowest_pressed = true);
        _button_str_fastest.onClick.AddListener(() => _str_fastest_pressed = true);

        _nextWaveButtonPressed = false;
        _buildArcherTowerButtonPressed = false;
        _buildCannonTowerButtonPressed = false;
        _buildIceTowerButtonPressed = false;
        _up_positon_pressed = false;
        _up_double_pressed = false;
        _up_range_pressed = false;
        _str_nearest_pressed = false;
        _str_lowest_pressed = false;
        _str_fastest_pressed = false;
    }

    internal static void UpdateBaseHealth(int health)
    {
        _text_baseHealth.text = $"Base Health: {health}";
    }

    internal static void UpdateGold(int gold)
    {
        _text_gold.text = $"Gold: {gold}";
    }

    internal static void UpdateCurrentWave(int waveNum)
    {
        _text_currentWave.text = $"Current Wave: {waveNum}";
    }
    internal static bool NextWaveButtonPressed()
    {
        bool pressed = _nextWaveButtonPressed;
        _nextWaveButtonPressed = false;
        return pressed;
    }
    internal static bool BuildArcherTowerButtonPressed()
    {
        bool pressed = _buildArcherTowerButtonPressed;
        _buildArcherTowerButtonPressed = false;
        return pressed;
    }
    internal static bool BuildCannonTowerButtonPressed()
    {
        bool pressed = _buildCannonTowerButtonPressed;
        _buildCannonTowerButtonPressed = false;
        return pressed;
    }
    internal static bool BuildIceTowerButtonPressed()
    {
        bool pressed = _buildIceTowerButtonPressed;
        _buildIceTowerButtonPressed = false;
        return pressed;
    }
    internal static bool UpPoisonButtonPressed()
    {
        bool pressed = _up_positon_pressed;
        _up_positon_pressed = false;
        return pressed;
    }
    internal static bool UpDoubleButtonPressed()
    {
        bool pressed = _up_double_pressed;
        _up_double_pressed = false;
        return pressed;
    }
    internal static bool UpRangeButtonPressed()
    {
        bool pressed = _up_range_pressed;
        _up_range_pressed = false;
        return pressed;
    }
    internal static bool StrNearestButtonPressed()
    {
        bool pressed = _str_nearest_pressed;
        _str_nearest_pressed = false;
        return pressed;
    }
    internal static bool StrLowestButtonPressed()
    {
        bool pressed = _str_lowest_pressed;
        _str_lowest_pressed = false;
        return pressed;
    }
    internal static bool StrFastestButtonPressed()
    {
        bool pressed = _str_fastest_pressed;
        _str_fastest_pressed = false;
        return pressed;
    }
    internal static string GetTowerID()
    {
        return _input_towerId.text;
    }
    internal static void EnableGameOverText()
    {
        _text_gameOver.gameObject.SetActive(true);
    }
    internal static void DisableGameOverText()
    {
        _text_gameOver.gameObject.SetActive(false);
    }
    internal static void EnableVictoryText()
    {
        _text_victory.gameObject.SetActive(true);
    }
    internal static void DisableVictoryText()
    {
        _text_victory.gameObject.SetActive(false);
    }
}
