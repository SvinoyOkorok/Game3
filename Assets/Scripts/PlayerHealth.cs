using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float invulnerableTime = 1f;
    private bool isInvulnerable;
    private float currentHealth;
    public event Action<bool> OnInvulnerabilityChanged;
    
    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if(!isInvulnerable)
        {
            currentHealth -= damage;
            if(currentHealth <= 0)
            {
                Death();
                return;
            }
            StartCoroutine(InvulnerableCoroutine());
        }
    }

    private IEnumerator InvulnerableCoroutine()
    {
        isInvulnerable = true;
        OnInvulnerabilityChanged?.Invoke(isInvulnerable);
        yield return new WaitForSeconds(invulnerableTime);
        isInvulnerable = false;
        OnInvulnerabilityChanged?.Invoke(isInvulnerable);
    }

    private void Death()
    {
        Time.timeScale = 0f;
    }
}
