using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform targetTower;
    public float moveSpeed = 2f;
    public int towerDamage = 10;
    public float attackDistance = 1.5f;

    private bool hasAttacked = false;

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.gameEnded)
        {
            return;
        }

        if (targetTower == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, targetTower.position);

        if (distance > attackDistance)
        {
            Vector3 direction = (targetTower.position - transform.position).normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;

            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
        else
        {
            AttackTower();
        }
    }

    private void AttackTower()
    {
        if (hasAttacked)
        {
            return;
        }

        hasAttacked = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.DamageTower(towerDamage);
            GameManager.instance.ShowInteractionText("The crystal tower was hit! -" + towerDamage + " HP");
        }

        Destroy(gameObject);
    }
}