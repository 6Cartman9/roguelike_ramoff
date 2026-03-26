using UnityEngine;

public class CharacterShooting : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float fireRate = 0.5f;
    public Transform shootPoint;

    private float nextFireTime = 0f;

    private void Update()
    {
        if (Time.time >= nextFireTime)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                Shoot(Vector2.up);
            }
            else if (Input.GetKey(KeyCode.DownArrow))
            {
                Shoot(Vector2.down);
            }
            else if (Input.GetKey(KeyCode.LeftArrow))
            {
                Shoot(Vector2.left);
            }
            else if (Input.GetKey(KeyCode.RightArrow))
            {
                Shoot(Vector2.right);
            }

            nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot(Vector2 direction)
    {
        GameObject projectileInstance = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        Projectile projectile = projectileInstance.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.SetDirection(direction);
            projectile.shooter = this; // Устанавливаем ссылку на CharacterShooting

            // Игнорирование коллизии с персонажем
            Physics2D.IgnoreCollision(projectileInstance.GetComponentInParent<Collider2D>(), GetComponentInParent<Collider2D>());
        }
    }

}
