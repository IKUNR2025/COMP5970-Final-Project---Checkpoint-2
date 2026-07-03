using UnityEngine;

public class TowerActivationZone : MonoBehaviour
{
    public CrystalTowerAttack towerAttack;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (towerAttack != null)
            {
                towerAttack.ActivateTower();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (towerAttack != null)
            {
                towerAttack.DeactivateTower();
            }
        }
    }
}