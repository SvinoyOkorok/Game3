using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private Rigidbody2D rb;
    private Vector2 direction;

    private void Update()
    {
        HandleMovement();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction * moveSpeed;
    }
    private void HandleMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        direction = new Vector2(x, y).normalized;
    }
}
