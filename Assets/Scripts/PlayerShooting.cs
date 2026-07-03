using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float shootCooldown = 0.3f;

    public int bulletDamage = 1;

    private float shootTimer = 0f;

    void Update()
    {
        shootTimer -= Time.deltaTime;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && shootTimer <= 0f)
        {
            Shoot();
            shootTimer = shootCooldown;
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
        {
            Debug.LogWarning("Bullet Prefab or Fire Point is missing.");
            return;
        }

        GameObject bulletObject = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        PlayerBullet bullet = bulletObject.GetComponent<PlayerBullet>();

        if (bullet != null)
        {
            bullet.damage = bulletDamage;
            bullet.SetDirection(transform.forward);
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.ShowInteractionText("Player fired an energy bullet.");
        }
    }

    public void IncreaseBulletDamage(int amount)
    {
        bulletDamage += amount;
    }
}