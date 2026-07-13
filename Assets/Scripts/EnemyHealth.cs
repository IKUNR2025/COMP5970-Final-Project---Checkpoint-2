using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 3;
    public int goldReward = 5;

    public void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log(gameObject.name + " took damage. Current health: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " defeated!");

        if (GameManager.instance != null)
        {
            GameManager.instance.AddGold(goldReward);
            GameManager.instance.EnemyDefeated();
            GameManager.instance.ShowInteractionText("Enemy defeated! +" + goldReward + " Gold");
        }

        Destroy(gameObject);
    }
}