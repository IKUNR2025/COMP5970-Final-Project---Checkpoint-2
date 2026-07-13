using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Resource")]
    public int gold = 0;

    [Header("Tower")]
    public int towerHealth = 100;
    public int maxTowerHealth = 100;

    [Header("Wave")]
    public int currentWave = 1;
    public int enemiesDefeated = 0;
    public int enemiesNeededToWin = 10;

    [Header("UI")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI interactionText;
    public TextMeshProUGUI towerHealthText;
    public TextMeshProUGUI waveText;

    [Header("Game State")]
    public bool gameEnded = false;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        UpdateGoldUI();
        UpdateTowerHealthUI();
        UpdateWaveUI();

        if (objectiveText != null)
        {
            objectiveText.text = "Objective: Defend the crystal tower and defeat 10 monsters.";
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

        if (gameEnded && Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    public void AddGold(int amount)
    {
        if (gameEnded) return;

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

    public void DamageTower(int damage)
    {
        if (gameEnded) return;

        towerHealth -= damage;

        if (towerHealth < 0)
        {
            towerHealth = 0;
        }

        UpdateTowerHealthUI();

        if (towerHealth <= 0)
        {
            LoseGame();
        }
    }

    public void EnemyDefeated()
    {
        if (gameEnded) return;

        enemiesDefeated++;
        UpdateWaveUI();

        if (enemiesDefeated >= enemiesNeededToWin)
        {
            WinGame();
        }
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

    private void UpdateTowerHealthUI()
    {
        if (towerHealthText != null)
        {
            towerHealthText.text = "Tower HP: " + towerHealth + " / " + maxTowerHealth;
        }
    }

    private void UpdateWaveUI()
    {
        if (waveText != null)
        {
            waveText.text = "Defeated: " + enemiesDefeated + " / " + enemiesNeededToWin;
        }
    }

    private void WinGame()
    {
        gameEnded = true;

        if (objectiveText != null)
        {
            objectiveText.text = "Victory! You defended the crystal tower.";
        }

        ShowInteractionText("You Win! Press R to restart.");
    }

    private void LoseGame()
    {
        gameEnded = true;

        if (objectiveText != null)
        {
            objectiveText.text = "Defeat! The crystal tower was destroyed.";
        }

        ShowInteractionText("Game Over! Press R to restart.");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}