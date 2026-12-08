using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header ("Player Reference")]
    PlayerAnimation playerAnimation;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] Enemy enemy;

    [Header("Player Movement")]
    Rigidbody2D playerRB;
    [SerializeField] float movSpeed = 5f;
    [SerializeField] float gravity = 20f;
    
    [SerializeField] float verticalVelocity = 0f;
   
    private bool isJumping = false;
    private bool isRunning = false;
    //bool isRunning = false;

    [Header("Jump ")]
    
    [SerializeField] LayerMask groundLayerMask;
    [SerializeField] Transform groundcheck;
    [SerializeField] private float playerOverlapRadius = 0.2f;
    private bool isGrounded;
    [SerializeField] float jumpForce = 11.5f;

    [Header ("Player Attack")]
    [SerializeField] private LayerMask enemyLayermask;
    [SerializeField] private float attackDistance = 1.5f;
    private bool isWeaponise;

    [SerializeField] private int playerHealth = 100;
    private int currentPlayerHealth = 0;

    private void Start()
    {
        playerAnimation = GetComponent<PlayerAnimation>();
        currentPlayerHealth = playerHealth;
        //spriteRenderer = GetComponent<SpriteRenderer>();
        //isWeaponise = false;
        playerRB = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Movement();
        PlayerAttack();
    }

    private void Movement()
    {
        // Weapon Holding Input         <---
        if (Input.GetKeyDown(KeyCode.E) && isWeaponise == false)
        {
            isWeaponise = true;
        }
        if (Input.GetKeyDown(KeyCode.F) && isWeaponise == true)
        {
            isWeaponise = false;
        }

        // Player Movement              <---
        float xAxis = 0f;
        if(xAxis == 0)
        {
            isRunning = false;
        }
        // bool isMoving = xAxis != 0f;

        if (Input.GetKey(KeyCode.A))
        {
            isRunning = true;
            Debug.Log("Left");
            spriteRenderer.flipX = true;
            //playerAnimation.Running();
            xAxis = -1f;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            isRunning = true;
            Debug.Log("Right");
            spriteRenderer.flipX = false;
            xAxis = 1f;
        }

        // Player Animation            <---
        /*
        if (playerAnimation != null)
        {
            if (isWeaponise)
            {
                if (xAxis != 0)
                {
                    playerAnimation.Run();
                }
                else
                {
                    playerAnimation.Idle();
                }
            }
            else
            {
                if (xAxis != 0)
                {
                    playerAnimation.RunSword();
                }
                else
                {
                    playerAnimation.IdleSword();
                }
            }
        }*/
        /*
        if(isWeaponise == true)
        {
            playerAnimation.IdleSword();
        }
        else if(isWeaponise == false){
            playerAnimation.Idle();
        }*/

        if (xAxis != 0f)
        {
            if (isWeaponise == true)
            {
                playerAnimation.RunSword();
            }
            else
            {
                playerAnimation.Run();
            }
        }
        else if (xAxis == 0f)
        {
            if (isWeaponise == true)
            {
                playerAnimation.IdleSword();
            }
            else
            {
                playerAnimation.Idle();
            }
        }

        // Move Logic using Code                -------
        // Vector3 playerVector = new Vector3(xAxis * movSpeed * Time.deltaTime, 0, 0);
        // transform.position += playerVector;

        // Move Logic using Rigidbody2D         *******
        playerRB.linearVelocity = new Vector2(xAxis * movSpeed,playerRB.linearVelocity.y);

        if(groundcheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundcheck.position, playerOverlapRadius, groundLayerMask);
        }
        // Player Jump with Rigidbody           *******      
        if (Input.GetKeyDown(KeyCode.W) && isGrounded || Input.GetKeyDown(KeyCode.UpArrow) && isGrounded)
        {
            //verticalVelocity = jumpForce;
            isGrounded = false;
            playerRB.linearVelocity = new Vector2(playerRB.linearVelocity.x, jumpForce);
            
            isJumping = true;
        }


        /*                                      
                                            
        // Player Jump with Rigidbody           -------
        
        // Gravity
        verticalVelocity -= gravity * Time.deltaTime;
        // Vertical Movement
        Vector3 verticalMovement = new Vector3(0, verticalVelocity *  Time.deltaTime, 0);
        // Jump Movement
        transform.position += verticalMovement;

        // Checks the Y = 0 for isGrounded = true   
        if (transform.position.y <= 0f)
        {
            transform.position = new Vector3(transform.position.x,0f, transform.position.z);
            verticalVelocity = 0f;
            isGrounded = true;

            if (isRunning && xAxis==0)
            {
                playerAnimation.Idle();
            }
            else if(!isRunning && xAxis!=0)
            {
                playerAnimation.Run();
            }
        }   */



        // Jump Animation
        if (playerAnimation != null)
        {
            if (isGrounded == false && isWeaponise == true)
            {
                playerAnimation.JumpSword();
            }
            else if(isGrounded == false && isWeaponise == false)
            {
                playerAnimation.Jump();
            }
        }

        //if (Input.GetKeyDown(KeyCode.E)) isWeaponise = true;
        //if (Input.GetKeyDown(KeyCode.F)) isWeaponise = false;

        /*
        // Animation 
        if (playerAnimation != null)
        {
            if (!isWeaponise)
            {
                playerAnimation.IdleSword();
            }
            else if (isWeaponise)
            {
                playerAnimation.Idle();
            }
        }*/
    }

    private void PlayerAttack()
    {
        //Vector2 attackDirection = spriteRenderer.flipX ? Vector2.right : Vector2.left;

        // Vector2 attackDir = spriteRenderer.flipX ? Vector2.left : Vector2.right;

        Vector2 attackDirection;
        if (spriteRenderer.flipX)
        {
            attackDirection = Vector2.left;
        }
        else
        {
            attackDirection = Vector2.right;
        }

        float slash = 20f;
            
        // Sword Attack
        RaycastHit2D hit;
        hit = Physics2D.Raycast(transform.position, attackDirection, attackDistance, enemyLayermask);

        

        if (Input.GetKey(KeyCode.E) && isWeaponise)
        {
            isWeaponise = true;
            playerAnimation.IdleSword();
            Debug.Log("Sworded");
        }
        else if (Input.GetKey(KeyCode.F))
        {
            isWeaponise = false;
        }

        if (isWeaponise == true && Input.GetButtonDown("Fire1") || isWeaponise == true && Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("FIREEE");

            if (hit.collider != null)
            {
                enemy.EnemyHealth();
                Debug.Log("Enemy Hit");
            }
            if (playerAnimation != null)
            {
                playerAnimation.SwordSlash();
            }
        }
        if (Input.GetKeyDown(KeyCode.S) && isWeaponise == true)
        {
            if (hit.collider != null)
            {
                enemy.EnemyHealth();
                Debug.Log("Enemy Hit");
            }
            if (playerAnimation != null)
            {
                playerAnimation.SwordStrike();
            }
        }
    }

    public void PlayerHealth(int damageAmount)
    {
        //currentPlayerHealth = playerHealth;
        currentPlayerHealth -= damageAmount;
        Debug.Log(currentPlayerHealth.ToString());
        if (currentPlayerHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

}
