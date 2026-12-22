using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public float enemyHP;
    public float enemyDamage;
    public float enemySpeed;
    public GameObject enemyPrefab;
}
