using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerProgressManager : MonoBehaviour
{
    
    public TMP_Text nameText;
    public TMP_Text levelText;
    public TMP_Text expText;
    public Slider expSlider;
    public TMP_Text level1StatusText;
    public TMP_Text level2StatusText;
    public TMP_Text level3StatusText;
    public Slider volumeSlider;
    public int expPerLevel = 100;
    private string playerName;
    private int currentLevel;
    private int totalEXP;
    private int storeInspected; // Level 1 progress (out of 5)

    void Start()
    {
        LoadProgress();
        ApplySettings();
        RefreshUI();
    }

    public void AddEXP(int amount)
    {
        totalEXP += amount;
        currentLevel = 1 + (totalEXP / expPerLevel);
        SaveProgress();
        RefreshUI();
    }

    public void AddStoreInspection()
    {
        storeInspected = Mathf.Min(storeInspected + 1, 5);
        AddEXP(20); 
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
        PlayerPrefs.Save();
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
        LoadProgress();
        RefreshUI();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game pressed (works on built Android APK).");
    }

    void LoadProgress()
    {
        playerName = PlayerPrefs.GetString("PlayerName", "Inspector Aiman");
        totalEXP = PlayerPrefs.GetInt("TotalEXP", 0);
        currentLevel = 1 + (totalEXP / expPerLevel);
        storeInspected = PlayerPrefs.GetInt("StoreInspected", 0);
    }

    void SaveProgress()
    {
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.SetInt("TotalEXP", totalEXP);
        PlayerPrefs.SetInt("StoreInspected", storeInspected);
        PlayerPrefs.Save();
    }

    void ApplySettings()
    {
        float vol = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = vol;
        if (volumeSlider != null)
            volumeSlider.value = vol;
    }

    public void RefreshUI()
    {
        if (nameText != null) nameText.text = playerName;
        if (levelText != null) levelText.text = $"Level {currentLevel}";
        if (expText != null) expText.text = $"{totalEXP % expPerLevel} / {expPerLevel} EXP";
        if (expSlider != null)
        {
            expSlider.maxValue = expPerLevel;
            expSlider.value = totalEXP % expPerLevel;
        }

        if (level1StatusText != null)
            level1StatusText.text = storeInspected >= 5
                ? "Level 1: Convenience Store — PASSED (5/5)"
                : $"Level 1: Convenience Store — {storeInspected}/5 Inspected";

        if (level2StatusText != null)
            level2StatusText.text = storeInspected >= 5
                ? "Level 2: Restaurant — UNLOCKED"
                : "Level 2: Restaurant — LOCKED";

        if (level3StatusText != null)
            level3StatusText.text = "Level 3: Supermarket — LOCKED";
    }
}