using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemy/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Enemy Stats")]
    public float maxHealth;
    public float damage;
    public float moveSpeed;
}