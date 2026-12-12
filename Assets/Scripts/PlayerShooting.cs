using System.Collections;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 3f;
    private float nextShootInterval;
    private bool isCanShoot = true;

    private void Start()
    {
        nextShootInterval = 1 / fireRate;
    }

    private void Update()
    {
        Shooting();
    }

    private void Shooting()
    {
        if(Input.GetMouseButton(0) && isCanShoot)
        {
            Bullet bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            bullet.Initialize(firePoint.transform.right);
            isCanShoot = false;
            StartCoroutine(NextShootCoroutine());
        }
    }

    private IEnumerator NextShootCoroutine()
    {
        yield return new WaitForSeconds(nextShootInterval);
        isCanShoot = true;
    }
}
