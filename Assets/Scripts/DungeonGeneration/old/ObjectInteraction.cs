using UnityEngine;

public class ObjectInteraction : MonoBehaviour
{
    private bool isDragging = false;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isDragging)
        {
            isDragging = true;
            rb.bodyType = RigidbodyType2D.Kinematic; // Переключаем на кинематику для управляемого перемещения
        }
        else if (isDragging)
        {
            isDragging = false;
            rb.bodyType = RigidbodyType2D.Static; // Переключаем на статику, чтобы объект не двигался после взаимодействия
        }
    }

    private void Update()
    {
        if (isDragging)
        {
            float horizontalInput = Input.GetAxis("Horizontal");
            float verticalInput = Input.GetAxis("Vertical");

            Vector2 moveDirection = new Vector2(horizontalInput, verticalInput);
            //rb.velocity = moveDirection * moveSpeed;
        }
    }
}
