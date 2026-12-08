using UnityEngine;

public class EN1 : MonoBehaviour
{
    //[SerializeField] private float movESpeed = 5f;
    Rigidbody2D enemyyRB;
    [SerializeField] private float enemyJump = 4f;
    bool isGrounded;
    bool isPlayerAbove;
    bool shouldJump;
    [SerializeField] private LayerMask groundLayerMask;
    [SerializeField] private float playerGroundHeight = 1.2f;

    // Player Ref
    [SerializeField] Transform playerTargetTransform;
    [SerializeField] private LayerMask playerLayerMask;
    private SpriteRenderer enemySpriteRenderer;

    // Enemy SO
    [SerializeField] EnemySO enemySO;
    [SerializeField] private float enemySpeed = 4f;
    private float enemyAttackZone;

    [SerializeField] private float jumpForce = 4;

    // Patrol 
    [SerializeField] private Transform[] patrolPoints;
    private int nextPatrolPoint = 1;

    private void Start()
    {

        enemySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        enemyyRB = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Direction
        float direction = Mathf.Sign(playerTargetTransform.position.x - transform.position.x);
        // Dir of Vector
        Vector2 vectorDir;

        if (transform.position.x < playerTargetTransform.position.x)
        {
            direction = 1;
            vectorDir = Vector2.right;
            enemySpriteRenderer.flipX = true;
        }
        else
        {
            direction = -1;
            vectorDir = Vector2.left;
            enemySpriteRenderer.flipX = false;
        }

        
        // Is Grounded
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, playerGroundHeight, groundLayerMask);

        // Player Above
        isPlayerAbove = Physics2D.Raycast(transform.position, Vector2.up + new Vector2(direction,0), 8, playerLayerMask);

        shouldJump = false;
        if (isGrounded)
        {
            Debug.Log("On Ground");
            // Base Move
            enemyyRB.linearVelocity = new Vector2(direction * enemySpeed, enemyyRB.linearVelocity.y);

            // Wall Ahead
            RaycastHit2D wallAhead = Physics2D.Raycast(transform.position, vectorDir, 2f, groundLayerMask);

            // PlatformAbove
            RaycastHit2D platformAbove = Physics2D.Raycast(transform.position, Vector2.up, 6f, groundLayerMask); 

            if(wallAhead)
            {
                //Debug.Log(wallAhead.);
                shouldJump = true;
            }
            if (isPlayerAbove && wallAhead)
            {
                shouldJump = true;
            }

        }
        else
        {
            Debug.Log("On Air");
        }
    }

    private void FixedUpdate()
    {
        if (isGrounded && shouldJump)
        {
            Vector2 direction = (playerTargetTransform.position - transform.position).normalized;
            Vector2 jumpDir = direction * jumpForce; ;
            Vector2 jumpUp = Vector2.up * jumpForce;
            //enemyyRB.AddForce(new Vector2(direction.x, jumpForce), ForceMode2D.Impulse);
            enemyyRB.AddForce(jumpUp, ForceMode2D.Impulse);
            shouldJump = false;
            
        }
    }
}
