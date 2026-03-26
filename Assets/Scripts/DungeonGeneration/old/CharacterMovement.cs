using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private void Update()
    {
        Vector2 moveDirection = new Vector2(
            Input.GetKey(KeyCode.D) ? 1 : Input.GetKey(KeyCode.A) ? -1 : 0,
            Input.GetKey(KeyCode.W) ? 1 : Input.GetKey(KeyCode.S) ? -1 : 0
        );
        moveDirection.Normalize();

        transform.position += (Vector3)moveDirection * moveSpeed * Time.deltaTime;
    }
}
