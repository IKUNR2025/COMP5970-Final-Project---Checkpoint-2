using UnityEngine;
using UnityEngine.InputSystem;

public class ShopNPC : MonoBehaviour
{
    public int upgradeCost = 10;

    public float speedUpgradeAmount = 1f;
    public int damageUpgradeAmount = 1;

    private bool playerInRange = false;
    private PlayerController playerController;
    private PlayerShooting playerShooting;

    void Update()
    {
        if (playerInRange && Keyboard.current.eKey.wasPressedThisFrame)
        {
            BuyUpgrade();
        }
    }

    private void BuyUpgrade()
    {
        if (GameManager.instance == null)
        {
            return;
        }

        bool success = GameManager.instance.SpendGold(upgradeCost);

        if (success)
        {
            if (playerController != null)
            {
                playerController.IncreaseMoveSpeed(speedUpgradeAmount);
            }

            if (playerShooting != null)
            {
                playerShooting.IncreaseBulletDamage(damageUpgradeAmount);
            }

            GameManager.instance.ShowInteractionText(
                "Upgrade purchased! Speed and bullet damage increased."
            );
        }
        else
        {
            GameManager.instance.ShowInteractionText(
                "Not enough gold. Need " + upgradeCost + " gold."
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            playerController = other.GetComponent<PlayerController>();
            playerShooting = other.GetComponent<PlayerShooting>();

            if (GameManager.instance != null)
            {
                GameManager.instance.ShowInteractionText(
                    "Press E to buy upgrade. Cost: " + upgradeCost + " gold."
                );
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            playerController = null;
            playerShooting = null;

            if (GameManager.instance != null)
            {
                GameManager.instance.HideInteractionText();
            }
        }
    }
}