using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class IngredientData
{
    public string ingredientName;
    public bool isHaram; // Check this if the ingredient is Haram / Wrong
}

[System.Serializable]
public class ShelfItemData
{
    public string productName;
    public IngredientData[] ingredients; // Add ingredient
}

public class InspectionMinigame : MonoBehaviour
{
    public ShelfItemData[] shelves;
        
    public GameObject minigamePanel;
    public TMP_Text productNameText;
    public Transform ingredientListContainer;   // Panel with a Vertical Layout Group
    public Toggle ingredientTogglePrefab;       // One Toggle prefab (with TMP_Text child)
        
    public GameObject movementUI;
        
    public NPCInteractable vendorNPC;
    public GameObject vendorIntroDialogue;     
    public GameObject vendorCompleteDialogue;  
    public GameObject resultPanel;
    public TMP_Text resultStatusText;
    public TMP_Text resultAccuracyText;
    public TMP_Text resultItemsText;
    public TMP_Text resultExpText;
    
    public PlayerProgressManager progressManager;
    public MainMenuController mainMenu;
    public int fullExpPerShelf = 20;
    public int failExpPerShelf = 10;
    public float passAccuracyThreshold = 70f;

    private List<Toggle> spawnedToggles = new List<Toggle>();
    private int activeShelfIndex = -1;
    private int completedShelves = 0;
    private int totalCorrectChecks = 0;
    private int totalPossibleChecks = 0;
    private int totalExpEarned = 0;
    private bool[] shelfDone;
    private bool inspectionStarted;

    void Start()
    {
        shelfDone = new bool[shelves.Length];
        if (minigamePanel != null) minigamePanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    public void OpenShelfMinigame(int shelfIndex)
    {
        if (shelfIndex < 0 || shelfIndex >= shelves.Length) return;
        if (shelfDone[shelfIndex]) return;

        activeShelfIndex = shelfIndex;
        ShelfItemData data = shelves[shelfIndex];
        productNameText.text = data.productName;

        // Clear old toggles
        foreach (Toggle t in spawnedToggles)
            Destroy(t.gameObject);
        spawnedToggles.Clear();

        // Spawn one toggle per ingredient on this shelf
        foreach (IngredientData ing in data.ingredients)
        {
            Toggle newToggle = Instantiate(ingredientTogglePrefab, ingredientListContainer);
            newToggle.isOn = false;
            TMP_Text label = newToggle.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = ing.ingredientName;
            spawnedToggles.Add(newToggle);
        }

        inspectionStarted = true;
        if (vendorIntroDialogue != null)
            vendorIntroDialogue.SetActive(false); // Never let intro dialogue hide behind minigame

        minigamePanel.SetActive(true);
        if (movementUI != null) movementUI.SetActive(false);
    }

    public void SubmitInspection()
    {
        ShelfItemData data = shelves[activeShelfIndex];
        int shelfCorrect = 0;

        for (int i = 0; i < data.ingredients.Length; i++)
        {
            bool playerFlaggedHaram = spawnedToggles[i].isOn;
            if (playerFlaggedHaram == data.ingredients[i].isHaram)
                shelfCorrect++;
        }

        totalCorrectChecks += shelfCorrect;
        totalPossibleChecks += data.ingredients.Length;

        bool passedShelf = (shelfCorrect == data.ingredients.Length);
        int earned = passedShelf ? fullExpPerShelf : failExpPerShelf;
        totalExpEarned += earned;

        if (progressManager != null)
            progressManager.AddEXP(earned);

        shelfDone[activeShelfIndex] = true;
        completedShelves++;

        minigamePanel.SetActive(false);
        if (movementUI != null) movementUI.SetActive(true);

        if (completedShelves >= shelves.Length && vendorNPC != null)
            vendorNPC.ResetInteract();
    }

    public void OnVendorInteract()
    {
        if (completedShelves < shelves.Length)
        {
            if (!inspectionStarted && vendorIntroDialogue != null)
                vendorIntroDialogue.SetActive(true);
        }
        else
        {
            if (vendorCompleteDialogue != null)
                vendorCompleteDialogue.SetActive(true);
            if (movementUI != null)
                movementUI.SetActive(false);
        }
    }

    public void ShowEvaluation()
    {
        if (vendorCompleteDialogue != null)
            vendorCompleteDialogue.SetActive(false);

        float accuracy = totalPossibleChecks > 0
            ? ((float)totalCorrectChecks / totalPossibleChecks) * 100f
            : 0f;
        bool passedOverall = accuracy >= passAccuracyThreshold;

        if (resultStatusText != null)
            resultStatusText.text = passedOverall ? "Inspection Passed!" : "Inspection Failed";
        if (resultAccuracyText != null)
            resultAccuracyText.text = $"Accuracy: {Mathf.RoundToInt(accuracy)}%";
        if (resultItemsText != null)
            resultItemsText.text = $"Items Inspected: {completedShelves}/{shelves.Length}";
        if (resultExpText != null)
            resultExpText.text = $"EXP Gained: +{totalExpEarned} EXP";

        resultPanel.SetActive(true);
    }

    public void ReturnToMainPage()
    {
        resultPanel.SetActive(false);
        completedShelves = 0;
        totalCorrectChecks = 0;
        totalPossibleChecks = 0;
        totalExpEarned = 0;
        shelfDone = new bool[shelves.Length];
        inspectionStarted = false;
        if (mainMenu != null) mainMenu.ShowMainMenu();
    }

    public void FinishInspection()
    {
        // Uncomment the line below if you also want Finish to wipe saved EXP/Level(This will be enabeled in further update):
        if (progressManager != null) 
            progressManager.ResetProgress();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}