using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private int startSize = 20;
    [SerializeField] private Transform container;
    private Queue<Bullet> pool = new Queue<Bullet>();

    private void Awake()
    {
        for(int i = 0; i < startSize; i++)
        {
            Bullet bullet = CreateBullet();
            pool.Enqueue(bullet);
        }
    }

    public Bullet GetBullet()
    {
        Bullet bullet;
        if(pool.Count == 0)
        {
            bullet = CreateBullet();
        }
        else
        {
            bullet = pool.Dequeue();
        }
        return bullet;
    }

    public void ReturnBullet(Bullet bullet)
    {
        if(pool.Contains(bullet))
        {
            return;   
        }
        bullet.gameObject.SetActive(false);
        pool.Enqueue(bullet);
    }

    private Bullet CreateBullet()
    {
        Bullet bullet = Instantiate(bulletPrefab, container);
        bullet.SetPool(this);
        bullet.gameObject.SetActive(false);
        return bullet;
    }
}
