using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 40f;
    [SerializeField] private float damage = 5f;
    [SerializeField] private float lifeTime = 2f;
    [SerializeField] private Rigidbody2D rb;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void Initialize(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Environment"))
        {
            Destroy(gameObject);
        }
    }
}
