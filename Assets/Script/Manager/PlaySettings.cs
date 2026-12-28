using TMPro;
using UnityEngine;

public sealed class PlaySettings : MonoBehaviour
{
    [SerializeField] private GameObject overlay;
    [SerializeField] private TMP_Text effectsLabel;
    [SerializeField] private TMP_Text vibrationLabel;

    internal static bool VibrationEnabled => PlayerPrefs.GetInt("VibrationEnabled", 1) != 0;
    internal static bool EffectsEnabled => PlayerPrefs.GetInt("SoundEffects", 1) != 0;

    private GameManager pausedGame;
    private bool previousPause;
    private float previousTimeScale;

    private void Start()
    {
        if (effectsLabel != null) effectsLabel.text = Label("SFX", EffectsEnabled);
        if (vibrationLabel != null) vibrationLabel.text = Label("VIBRATION", VibrationEnabled);
    }

    public void ToggleSettings()
    {
        if (overlay == null) return;
        if (overlay.activeSelf)
        {
            Resume();
            return;
        }
        if (GameManager.Inst == null) return;
        pausedGame = GameManager.Inst;
        previousPause = pausedGame.gamePaused;
        previousTimeScale = Time.timeScale;
        pausedGame.gamePaused = true;
        Time.timeScale = 0f;
        SpawnManager.Inst?.CancelAim();
        overlay.SetActive(true);
    }

    public void Resume()
    {
        if (overlay != null) overlay.SetActive(false);
        RestorePause();
    }

    public void GoHome()
    {
        Resume();
        if (StageManager.Inst != null) SaveManager.Inst?.SaveGame();
        SceneFlow.LoadMain();
    }

    public void ReplayTutorial()
    {
        Resume();
        if (StageManager.Inst != null) SaveManager.Inst?.SaveGame();
        SceneFlow.LoadTutorial();
    }

    public void ToggleEffects()
    {
        Toggle("SoundEffects");
        if (effectsLabel != null) effectsLabel.text = Label("SFX", EffectsEnabled);
    }

    public void ToggleVibration()
    {
        Toggle("VibrationEnabled");
        if (vibrationLabel != null) vibrationLabel.text = Label("VIBRATION", VibrationEnabled);
    }

    private static void Toggle(string key)
    {
        PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key, 1) != 0 ? 0 : 1);
        PlayerPrefs.Save();
    }

    private static string Label(string name, bool enabled) => name + (enabled ? "  ON" : "  OFF");

    private void OnDisable() => RestorePause();

    private void RestorePause()
    {
        if (ReferenceEquals(pausedGame, null)) return;
        if (pausedGame != null) pausedGame.gamePaused = previousPause;
        Time.timeScale = previousTimeScale;
        pausedGame = null;
    }
}
