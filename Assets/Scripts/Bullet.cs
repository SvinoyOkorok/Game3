using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 40f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float lifeTime = 2f;
    private float damage = 1f;
     private float lifeTimer;
    private BulletPool pool;

    private void OnEnable()
    {
        lifeTimer = lifeTime;
    }

    private void Update()
    {
        lifeTimer -= Time.deltaTime;
        if(lifeTimer <= 0)
        {
            ReturnToPool();
        }
    }

    public void SetPool(BulletPool bulletPool)
    {
        pool = bulletPool;
    }

    public void Initialize(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Environment"))
        {
            ReturnToPool();
        }
        if(collision.CompareTag("Enemy"))
        {
            collision.GetComponent<Enemy>().TakeDamage(damage);
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        rb.linearVelocity = Vector2.zero;
        pool.ReturnBullet(this);
    }
}
