using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private NavMeshAgent navMeshAgent;
    private Transform playerTransform;
    private float currentHP;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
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
        Debug.Log(navMeshAgent.velocity.magnitude);
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        if(currentHP <= 0)
        {
            Death();
        }
    }

    private void Death()
    {
        Destroy(gameObject);
    }
}
