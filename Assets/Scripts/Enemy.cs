using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private NavMeshAgent navMeshAgent;
    private PlayerHealth playerHealth;
    private Transform playerTransform;
    private float currentHP;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        playerHealth = player.GetComponent<PlayerHealth>();
        playerTransform = player.transform;
        currentHP = enemyData.enemyHP;
        navMeshAgent.updateRotation = false;
        navMeshAgent.updateUpAxis = false;
        navMeshAgent.speed = enemyData.enemySpeed;
     }

    private void Update()
    {
        if(playerTransform != null)
        {
            navMeshAgent.SetDestination(playerTransform.position);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            playerHealth.TakeDamage(enemyData.enemyDamage);
        }
    }

    private void Death()
    {
        Destroy(gameObject);
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        if(currentHP <= 0)
        {
            Death();
        }
    }
}
