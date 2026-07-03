using UnityEngine;

public class CrystalTowerAttack : MonoBehaviour
{
    public float attackRange = 10f;
    public float damageRadius = 4f;
    public float attackCooldown = 1.5f;
    public int damage = 1;

    public GameObject areaEffectPrefab;
    public Transform firePoint;

    private float attackTimer = 0f;
    private bool towerActive = false;

    void Update()
    {
        if (!towerActive)
        {
            return;
        }

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            Transform target = FindNearestEnemy();

            if (target != null)
            {
                AreaAttack(target.position);
                attackTimer = attackCooldown;
            }
        }
    }

    private Transform FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        Transform nearestEnemy = null;
        float shortestDistance = attackRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance <= shortestDistance)
            {
                shortestDistance = distance;
                nearestEnemy = enemy.transform;
            }
        }

        return nearestEnemy;
    }

    private void AreaAttack(Vector3 centerPosition)
    {
        Collider[] hitColliders = Physics.OverlapSphere(centerPosition, damageRadius);

        foreach (Collider hit in hitColliders)
        {
            if (hit.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();

                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(damage);
                }
            }
        }

        if (areaEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                areaEffectPrefab,
                centerPosition,
                Quaternion.identity
            );

            Destroy(effect, 0.5f);
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.ShowInteractionText("Crystal tower used area attack!");
        }

        Debug.Log("Area attack triggered at: " + centerPosition);
    }

    public void ActivateTower()
    {
        towerActive = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.ShowInteractionText("Crystal tower activated. Area attack is online.");
        }
    }

    public void DeactivateTower()
    {
        towerActive = false;

        if (GameManager.instance != null)
        {
            GameManager.instance.ShowInteractionText("Move close to the crystal tower to activate area attack.");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}