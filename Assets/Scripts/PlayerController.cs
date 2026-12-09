using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    private Rigidbody2D rd;
    public float speed = 5f;
    public float jumpForce = 7f;
    private Animator animator;
    private bool isGrouded;
    private bool facingRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        rd.velocity = new Vector2(move * speed, rd.velocity.y);

        float speedAnimation = Mathf.Abs(move);
        animator.SetFloat("Speed", speedAnimation);

        if (move > 0 && !facingRight){
            Flip();
        } else if (move < 0 && facingRight) {
            Flip();
        }

        //Salto

        if(Input.GetKeyDown(KeyCode.Space) && isGrouded){

            rd.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            isGrouded = false;

            animator.SetBool("IsJump", true);
        }
        
    }

    void OnCollisionEnter2D(Collision2D collision) {

        if(collision.gameObject.CompareTag("Ground")){
            isGrouded = true;
            animator.SetBool("IsJump", false);
        }

    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")){
            isGrouded = false;
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
    
}
