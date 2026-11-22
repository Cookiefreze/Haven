using UnityEngine;
using UnityEngine.InputSystem;


public class jumpScriptPlayer : MonoBehaviour
{
        public int jumpT =  1;
        private bool TouchingGround = false;
        public InputActionReference jump;
        public float jumpPower = 20f;
        public Rigidbody2D rb;
        public Animator animator;






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        
    }
    void Update()
    {
                TouchingGround = false;
                        if(jump.action.WasPressedThisFrame() && jumpT != 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpPower);
            jumpT -= 1;
             setJumpState();
             

 
        }  
    }
    void LateUpdate()
    {
            if (!TouchingGround)
        {
                animator.SetBool("IsOnGround",false);
        }
            // set Velocity Y for animation
                animator.SetFloat("VelocityY", rb.linearVelocityY);
    }
       public void setJumpState(){
        animator.SetTrigger("IsJumping");
    }
    public void touchGrass()
    {
        jumpT = 1;
            animator.SetBool("IsOnGround",true);
            TouchingGround = true;
    }
}
