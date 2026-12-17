using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "ScriptableObjects/EnemySO")]
public class EnemySO : ScriptableObject
{
    public string enemyName;
    public int maxHealth = 30;
    public int damage = 10;

    [Header("AI")]
    public float roamSpeed = 2f;
    public float chaseSpeed = 4.5f;
    public float detectRange = 8f;
    public float attackRange = 1.8f;
    public float attackCooldown = 1.5f;
}