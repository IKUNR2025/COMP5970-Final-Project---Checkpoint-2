using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int gold = 0;

    public TextMeshProUGUI goldText;
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI interactionText;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        UpdateGoldUI();

        if (objectiveText != null)
        {
            objectiveText.text = "Objective: Protect the crystal tower and prepare for monster attacks.";
        }

        HideInteractionText();
    }

    private void Update()
    {
        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            AddGold(10);
            ShowInteractionText("Test: +10 Gold");
        }
    }

    public void AddGold(int amount)
    {
        gold += amount;
        UpdateGoldUI();
    }

    public bool SpendGold(int amount)
    {
        if (gold >= amount)
        {
            gold -= amount;
            UpdateGoldUI();
            return true;
        }

        ShowInteractionText("Not enough gold.");
        return false;
    }

    public void ShowInteractionText(string message)
    {
        if (interactionText != null)
        {
            interactionText.text = message;
        }
    }

    public void HideInteractionText()
    {
        if (interactionText != null)
        {
            interactionText.text = "";
        }
    }

    private void UpdateGoldUI()
    {
        if (goldText != null)
        {
            goldText.text = "Gold: " + gold;
        }
    }
}