using UnityEngine;

[CreateAssetMenu (fileName ="EnemySO", menuName = "ScriptableObjects/Enemy Data")]
public class EnemySO : ScriptableObject
{
    [Header("Target Damage to Enemy")]
    public int targetDamageToEnemy;

    [Header("Enemy Damage to Target")]
    public int enemyDamageToTarget;
    public int nextAttackDuration;    // Duration between next attack

    [Header("Enemy Info")]
    public float enemyAttackZone; // Enemy area to attack 
    public float enemyReactZone;  // Enemy area to chase
    public float enemySpeed;
    public int enemyHealth;
}
