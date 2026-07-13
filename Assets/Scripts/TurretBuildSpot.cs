using UnityEngine;
using UnityEngine.InputSystem;

public class TurretBuildSpot : MonoBehaviour
{
    public GameObject turretPrefab;
    public Transform buildPoint;
    public int buildCost = 20;

    private bool playerInRange = false;
    private bool turretBuilt = false;

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.gameEnded)
        {
            return;
        }

        if (playerInRange && !turretBuilt && Keyboard.current.eKey.wasPressedThisFrame)
        {
            BuildTurret();
        }
    }

    private void BuildTurret()
    {
        if (turretPrefab == null || buildPoint == null)
        {
            Debug.LogWarning("Turret prefab or build point is missing.");
            return;
        }

        if (GameManager.instance == null)
        {
            return;
        }

        bool success = GameManager.instance.SpendGold(buildCost);

        if (success)
        {
            Instantiate(
                turretPrefab,
                buildPoint.position,
                Quaternion.identity
            );

            turretBuilt = true;
            GameManager.instance.ShowInteractionText("Auto turret built!");
        }
        else
        {
            GameManager.instance.ShowInteractionText("Not enough gold. Need " + buildCost + " gold.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (GameManager.instance != null)
            {
                if (!turretBuilt)
                {
                    GameManager.instance.ShowInteractionText(
                        "Press E to build Auto Turret. Cost: " + buildCost + " Gold."
                    );
                }
                else
                {
                    GameManager.instance.ShowInteractionText("Auto Turret already built here.");
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (GameManager.instance != null)
            {
                GameManager.instance.HideInteractionText();
            }
        }
    }
}