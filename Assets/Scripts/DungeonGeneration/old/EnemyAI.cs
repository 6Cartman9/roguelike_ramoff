using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public Transform shootPoint;
    public GameObject projectilePrefab;
    public float moveSpeed = 3.0f;
    public float shootInterval = 2.0f;

    private float lastShootTime = 0f;

    private void Update()
    {
        if (player != null)
        {
            Vector3 directionToPlayer = player.position - transform.position;
            directionToPlayer.Normalize();
            transform.Translate(directionToPlayer * moveSpeed * Time.deltaTime);

            if (Time.time - lastShootTime >= shootInterval)
            {
                Shoot();
                lastShootTime = Time.time;
            }
        }
    }

    void Shoot()
    {
        if (shootPoint != null && projectilePrefab != null)
        {
            Vector3 shootDirection = (player.position - shootPoint.position).normalized;

            GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
            Physics2D.IgnoreCollision(projectile.GetComponent<Collider2D>(), GetComponent<Collider2D>());
            projectile.GetComponent<Projectile>().SetDirection(shootDirection);
        }
    }
}
