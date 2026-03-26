using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public int damageAmount = 10;
    public float lifetime = 5f;

    private Vector2 direction; // ѕеременна€ дл€ хранени€ направлени€ движени€

    public CharacterShooting shooter;

    private void Start()
    {
        Destroy(gameObject, lifetime); 
    }

    public void SetDirection(Vector2 dir)
    {
        direction = dir;
    }

    private void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Destructible destructible = other.GetComponent<Destructible>();
        if (destructible != null)
        {
            destructible.TakeDamage(damageAmount);
        }

        Destroy(gameObject);
    }
}
