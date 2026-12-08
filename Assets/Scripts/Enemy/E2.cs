using UnityEngine;

public class E2 : MonoBehaviour
{
    //[SerializeField] private float movESpeed = 5f;
    Rigidbody2D enemyyRB;
    [SerializeField] private float enemyJump = 4f;
    bool enemyGrounded;

    // Player Ref
    [SerializeField] Transform playerTargetTransform;
    [SerializeField] private LayerMask playerLayerMask;

    // Enemy SO
    [SerializeField] EnemySO enemySO;
    private float enemySpeed;
    private float enemyAttackZone;

    // Patrol 
    [SerializeField] private Transform[] patrolPoints;
    private int nextPatrolPoint= 1;

    private void Start()
    {
        enemyyRB = GetComponent<Rigidbody2D>();
        enemySpeed = enemySO.enemySpeed;
        enemyAttackZone = enemySO.enemyAttackZone;
    }

    private void Update()
    {
        // Chase();
        PatrolPoint();
    }

    private void Chase()
    {
        /*  Move with Distance and MoveTowards
        float distance = Vector2.Distance(transform.position, playerTargetTransform.position);
        transform.position = Vector2.MoveTowards(transform.position, playerTargetTransform.position, enemySpeed * Time.deltaTime);
        */

        float direction;
        Vector2 vectorRay;

        enemyGrounded = true;
        float distance = Vector2.Distance(transform.position, playerTargetTransform.position);


        if (playerTargetTransform.position.x > transform.position.x)
        {
            direction = 1;
            vectorRay = Vector2.right;
        }
        else
        {
            direction = -1;
            vectorRay = Vector2.left;
        }

        bool isPlayerOnGround, isPlayerInAir;
        isPlayerOnGround = Physics2D.Raycast(transform.position, vectorRay, 10, playerLayerMask);
        isPlayerInAir = playerTargetTransform.position.y > transform.position.y + 3;
        //isPlayerOnGround = playerTargetTransform.position.y > transform.position.y - 1;
        if (distance > enemyAttackZone)
        {
            
            if (isPlayerOnGround)
            {
                enemyyRB.linearVelocity = new Vector2(direction * enemySpeed, enemyyRB.linearVelocity.y);
            }
            else if(isPlayerInAir)
            {
                enemyyRB.linearVelocity = new Vector2(direction * enemySpeed, enemyyRB.linearVelocity.y);
                Jump();
            }
        }
        else
        {
            enemyyRB.linearVelocity = new Vector2(0, enemyyRB.linearVelocity.y);
        }
    }

    private void FindPlayerInAir()
    {

    }

    private void Jump()
    {
        enemyGrounded = false;
        enemyyRB.linearVelocity = new Vector2(0, enemyJump);
        enemyGrounded = true;
    }

    private void PatrolPoint()
    {
        float distancePatrol = Vector2.Distance(transform.position, patrolPoints[nextPatrolPoint].transform.position);
        transform.position = Vector2.MoveTowards(transform.position, patrolPoints[nextPatrolPoint].transform.position,enemySpeed * Time.deltaTime);

        if (distancePatrol < 1.5)
        {
            nextPatrolPoint++;
            if (nextPatrolPoint == patrolPoints.Length)
            {
                nextPatrolPoint = 0;
            }
        }
    }
}
