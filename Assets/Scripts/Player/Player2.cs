using Unity.VisualScripting;
using UnityEngine;

public class Player2 : MonoBehaviour
{
    Rigidbody2D rb2D;
    [SerializeField] private float movSpeeed = 5;
    [SerializeField] private float jumpForce = 5;
    [SerializeField] private float overlapArea = 0.2f;
    bool isGrounded;
    [SerializeField] LayerMask groundLayerMask;
    [SerializeField] Transform groundcheck;

    private void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();

        
        
    }

    private void Update()
    {
        Checkground();
        float xAxis1 = Input.GetAxis("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            isGrounded = false;
            rb2D.linearVelocity = new Vector2(0, jumpForce);
            
        }
        // Vector3 playerMovee = new Vector3 (xAxis1 * movSpeeed * Time.deltaTime, 0, 0);
        // transform.position += playerMovee ;

        rb2D.linearVelocity  = new Vector2(xAxis1 * movSpeeed, rb2D.linearVelocity.y);
        
       // rb.linearVelocity = new 
    }

    private void Checkground()
    {
        if (groundcheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundcheck.position, overlapArea, groundLayerMask);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundcheck.position, overlapArea);
    }
}
