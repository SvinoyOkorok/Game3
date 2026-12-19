using System;
using System.Collections;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 3f;
    [SerializeField] private int maxAmmo = 5;
    [SerializeField] private int currentAmmo;
    [SerializeField] private BulletPool bulletPool;
    private float reloadTime = 1.5f;
    private float reloadTimer;
    private bool isReloading;
    private float nextShootInterval;
    private bool isCanShoot = true;
    public event Action<int, int> OnAmmoChanged;
    public event Action<bool> OnReloadStateChanged;
    public float ReloadProgress => (reloadTime - reloadTimer) / reloadTime;

    private void Start()
    {
        nextShootInterval = 1 / fireRate;
        currentAmmo = maxAmmo;
        reloadTimer = reloadTime;
        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
    }

    private void Update()
    {
        Shooting();
        if(Input.GetKeyDown(KeyCode.R) && !isReloading && currentAmmo != maxAmmo)
        {
            Reload();
        }
        
        if(isReloading)
        {
            UpdateReloadTimer();
        }

    }

    private void Shooting()
    {
        if(Input.GetMouseButton(0) && isCanShoot && !isReloading)
        {
            Bullet bullet = bulletPool.GetBullet();
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = firePoint.rotation;
            bullet.gameObject.SetActive(true);
            bullet.Initialize(firePoint.transform.right);
            isCanShoot = false;
            StartCoroutine(NextShootCoroutine());
            currentAmmo--;
            OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
            if(currentAmmo <= 0 && !isReloading)
            {
                Reload();
            }
        }
    }

    private IEnumerator NextShootCoroutine()
    {
        yield return new WaitForSeconds(nextShootInterval);
        isCanShoot = true;
    }

    private void Reload()
    {
        isReloading = true;
        isCanShoot = false;
        OnReloadStateChanged?.Invoke(isReloading);
    }

    private void UpdateReloadTimer()
    {
        reloadTimer -= Time.deltaTime;
        if(reloadTimer <= 0)
        {
            isReloading = false;
            isCanShoot = true;
            reloadTimer = reloadTime;
            currentAmmo = maxAmmo;
            OnReloadStateChanged?.Invoke(isReloading);
            OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
        }
    }
}
