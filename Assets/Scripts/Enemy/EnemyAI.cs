using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Reference")]
    Rigidbody2D enemyRB;
    [SerializeField] EnemySO enemySO;
    Animator animEnemy;
    SpriteRenderer spriteRenderer;

    // Jump
    [SerializeField] private float jumpForce = 5f;


    [Header("Ground Check")]
    [SerializeField] Transform enemyGroundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayerMask;
    private bool isGrounded;

    [Header("Chase")]
    [SerializeField] Transform playerTargetTransform;
    [SerializeField] private float movSpeed = 3f;

    [Header("Enemy Attack")]
    [SerializeField] private float attackZone = 1f;
    private bool isAtatcking;

    [Header("Fall Back Points")]
    private Transform currentPoint;
    private Transform nextPoint;
    public GameObject[] patrolPoints = new GameObject[5];
    //[SerializeField] private Transform patrolpoint2;
    //[SerializeField] private Transform patrolpoint3;
    //[SerializeField] private Transform patrolpoint4;

    [Header("Enemy SO")]
    private int health;
    private float enemySpeed;
    private float enemyAttackZone;

    private void Start()
    {
        enemyRB = GetComponent<Rigidbody2D>();
        //enemySO = GetComponent<EnemySO>();
        animEnemy = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        health = enemySO.enemyHealth;
        enemySpeed = enemySO.enemySpeed;
        enemyAttackZone = enemySO.enemyAttackZone;
    }

    private void Update()
    {
        // Ground Check
        if (enemyGroundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(enemyGroundCheck.position, groundCheckRadius, groundLayerMask);
        }
        Chase();
        //FallBack();
    }

    private void Flip()
    {
        spriteRenderer.flipX = true;
    }

    private void EnemyJump()
    {
        enemyRB.linearVelocity = new Vector2(0,jumpForce);
    }

    private void Movement()
    {
        float enemyDistance = Vector2.Distance(playerTargetTransform.position,transform.position);

        enemyRB.linearVelocity = new Vector2(enemyRB.linearVelocity.x,enemyRB.linearVelocity.y);

        //enemyRB.linearVelocity = new Vector2(enemyRB.linearVelocity.x, jumpForce);
    }

    private void Chase()
    {
        float distance = Vector2.Distance(transform.position, playerTargetTransform.position);

        if(distance > enemyAttackZone)
        {
            transform.position = Vector2.MoveTowards(transform.position,playerTargetTransform.position, enemySpeed * Time.deltaTime);
        }
    }

    private void Attack()
    {

    }

    private void FallBack()
    {
        //Vector2 playerPatrol = Vector2.MoveTowards()
        /*
        currentPoint.position = patrolpoint1.position;

        if(currentPoint.position == patrolpoint1.position)
        {
            transform.position = Vector2.MoveTowards(transform.position, patrolpoint2.position, enemySpeed * Time.deltaTime);
        }
        else if(currentPoint.position == patrolpoint2.position)
        {
            transform.position = Vector2.MoveTowards(transform.position, patrolpoint3.position, enemySpeed * Time.deltaTime);
        }
        else if (currentPoint.position == patrolpoint3.position)
        {
            transform.position = Vector2.MoveTowards(transform.position, patrolpoint4.position, enemySpeed * Time.deltaTime);
        }
        else if (currentPoint.position == patrolpoint4.position)
        {
            transform.position = Vector2.MoveTowards(transform.position, patrolpoint1.position, enemySpeed * Time.deltaTime);
        }
        */
    }

    private void Health()
    {

    }

    private void Dead()
    {

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(enemyGroundCheck.position, groundCheckRadius);
        /*
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(patrolpoint1.position, 0.5f);
        Gizmos.DrawWireSphere(patrolpoint2.position, 0.5f);
        Gizmos.DrawWireSphere(patrolpoint3.position, 0.5f);
        Gizmos.DrawWireSphere(patrolpoint4.position, 0.5f);*/
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyJump();
    }
}
