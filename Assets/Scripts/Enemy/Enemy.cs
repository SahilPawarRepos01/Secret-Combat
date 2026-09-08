using System.Collections;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.EventSystems;

public class Enemy : MonoBehaviour
{
    //[Header("Enemy Health")]
    //[SerializeField] private float enemyHealth = 100;

    [Header ("Enemy Reference")]
    [SerializeField] EnemySO enemySO;
    [SerializeField] private Transform targetTransform;
    private Animator enemyAnim;
    private SpriteRenderer enemySpriteRenderer;
    [SerializeField] private LayerMask playerLayerMask;

    [Header("Enemy Attack")]
    private float currentPos = 0;
    private float targetcurrentpos;
    private bool isAttacking = false;

    private float currentdamage;

    [Header("EnemySO")]
    private int currentHealth; // Current Health
    private int attackDamage; // Damage to Enemy by Player
    private float enemyReact; // ENemtZone
    [SerializeField] private float targetAttackZone = 1; // Distance between player and enemy
    [SerializeField] private float targetZone = 2f;

    private void Start()
    {
        // EnemySO
        if (enemySO != null)
        {
            currentHealth = enemySO.enemyHealth;
        }
        attackDamage = enemySO.targetDamageToEnemy;
        enemyReact = enemySO.enemyReactZone;
        enemyAnim = GetComponentInChildren<Animator>();
        enemySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        targetTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        
    }

    private void Update()
    {
        float distance = Vector2.Distance(targetTransform.position, transform.position);

        if (distance <= enemySO.enemyAttackZone)// && !isAttacking)
        {
            if (!isAttacking)
            {
                enemyAnim.SetBool("isWRunning", false);
                StartCoroutine(AttackTargets());
            }
        }
        else if (distance <= enemySO.enemyReactZone)// && !isAttacking)
        {
            FollowTarget();
        }
        else //if (!isAttacking)
        {
            enemyAnim.SetBool("isWRunning", false);
        }

    }

    private void FollowTarget()
    {
        enemyAnim.SetBool("isWRunning", true);

        float direction = targetTransform.position.x > transform.position.x ? 1 : -1;

        if(targetTransform.position.x > transform.position.x)
        {
            direction = 1;
            enemySpriteRenderer.flipX = true;
        }
        else
        {
            direction = -1;
            enemySpriteRenderer.flipX = false;
        }

        // enemySpriteRenderer.flipX = direction < 0;
        
        /*if (currentPos < targetcurrentpos)
        {
            enemySpriteRenderer.flipX = true;
        }
        else if (currentPos > targetcurrentpos)
        {
            enemySpriteRenderer.flipX = false;
        }*/

        Vector3 followTarget = targetTransform.position - transform.position;
        Vector3 moveEnemytoTarget = new Vector3(targetTransform.position.x, transform.position.y, transform.position.z);
        
        followTarget.Normalize();

        //transform.position += moveEnemytoTarget * enemySO.enemySpeed * Time.deltaTime;      <--- ***
        transform.position = Vector3.MoveTowards(transform.position, moveEnemytoTarget, enemySO.enemySpeed * Time.deltaTime);
        //StartCoroutine(AttackTargets());


        //transform.position = targetTransform.position;
        //transform.position += EnemyTransform.transform.position;

    }

    IEnumerator AttackTargets()
    {
        isAttacking = true;
        enemyAnim.SetBool("isWRunning",false);
        enemyAnim.SetTrigger("isAttackTarget");
        
        //ColliderHit hit2D = Physics2D.OverlapCircle(transform.position, enemySO.enemyAttackZone, playerLayerMask);

        Collider2D hitPlayer = Physics2D.OverlapCircle(transform.position, enemySO.enemyAttackZone, playerLayerMask);
        if (hitPlayer != null && hitPlayer.TryGetComponent<Player>(out Player player))
        {
            player.PlayerHealth(enemySO.enemyDamageToTarget);
        }

        float nextAttackDuration;
        if (enemySO.nextAttackDuration > 0)
        {
            nextAttackDuration = enemySO.nextAttackDuration;
        }
        else
        {
            nextAttackDuration = 3;
        }

        yield return new WaitForSeconds(nextAttackDuration);
        isAttacking = false;

        /*while (targetTransform != null)
        {
            // enemyAnim.SetBool("isWRunning", false);

            enemyAnim.SetTrigger("isAttackTarget");
            if (enemySO.damageDuration < 0)
            {
                TargetDamage();
                enemyAnim.SetTrigger("isAttackTarget");
                Debug.Log("Player is under attack");
            }

            yield return new WaitForSeconds(enemySO.damageDuration);
            // enemyAnim.SetBool("isWRunning", false);
        }*/

        //enemyAnim.SetBool("isWRunning", false);
    }

    private void TargetDamage()
    {
        currentdamage = enemySO.enemyDamageToTarget;
    }

    // Damage by Player
    public void EnemyHealth()
    {
        currentHealth -= attackDamage;
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
