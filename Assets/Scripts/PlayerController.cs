using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rd;
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    private Animator animator;
    private bool isGrounded;
    private bool facingRight = true;

    void Start(){
        rd = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update(){

        float move = Input.GetAxis("Horizontal");
        rd.linearVelocity = new Vector2(move * moveSpeed, rd.linearVelocity.y);

        float speedAnimation = Mathf.Abs(move);
        animator.SetFloat("Speed", speedAnimation);

        if (move > 0 && !facingRight){
            Flip();
        } else if (move < 0 && facingRight){
            Flip();
        }

        // Salto
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded){
            rd.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
            animator.SetBool("IsJump", true);
        }
    }

    void OnCollisionEnter2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Ground")){
            isGrounded = true;
            animator.SetBool("IsJump", false);
        }
    }

    void OnCollisionExit2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Ground")){
            isGrounded = false;
        }
    }

    void Flip(){
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}