using TMPro;
using UnityEngine.UI;

internal static class GameUISingleton
{
    static TMP_Text _text_baseHealth;
    static TMP_Text _text_gold;
    static TMP_Text _text_currentWave;
    static TMP_Text _text_gameOver;
    static Button _button_nextWave;
    static bool _nextWaveButtonPressed;
    internal static void Init(TMP_Text text_baseHealth, TMP_Text text_gold, TMP_Text text_currentWave, TMP_Text text_gameOver, Button button_nextWave)
    {
        _text_baseHealth = text_baseHealth;
        _text_gold = text_gold;
        _text_currentWave = text_currentWave;
        _text_gameOver = text_gameOver;
        _button_nextWave = button_nextWave;

        _button_nextWave.onClick.AddListener(() => _nextWaveButtonPressed = true);

        _nextWaveButtonPressed = false;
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
    internal static void EnableGameOverText()
    {
        _text_gameOver.gameObject.SetActive(true);
    }
    internal static void DisableGameOverText()
    {
        _text_gameOver.gameObject.SetActive(false);
    }
}
