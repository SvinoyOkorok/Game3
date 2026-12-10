using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private Rigidbody2D rb;
    private Vector2 direction;

    private void Update()
    {
        ReadMovementInput();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction * moveSpeed;
    }
    private void ReadMovementInput()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        direction = new Vector2(x, y).normalized;
    }
}
