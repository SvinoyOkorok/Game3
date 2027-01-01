using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private void OnEnable()
    {
        playerHealth.OnInvulnerabilityChanged += InvulnerableVisual;
    }

    private void OnDisable()
    {
        playerHealth.OnInvulnerabilityChanged -= InvulnerableVisual;
    }

    private void InvulnerableVisual(bool isInvulnerable)
    {
        if(isInvulnerable)
        {
            spriteRenderer.color = new Color(1f, 1f, 1f, 0.5f);
        }
        else if(!isInvulnerable)
        {
            spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
        }
    }
}
