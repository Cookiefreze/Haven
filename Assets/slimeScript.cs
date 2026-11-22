using System;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public class Slime : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed;
    public float rotationSpeed = 180f;
    private float _moveDirection;
    public Animator animator;

    public InputActionReference move;
    public InputActionReference eat;
    public float health = 5;
    public eatScript eatScript;
    public Rigidbody2D rigidbody2D;
    public bool knock = false;
    public float _dir;
    public deathScript deathScript;
    public float eatCd = 0f;
    public float Spd = 1;


    void Start()
    {
        
    }

    // Update is called once per frame
    
    void Update()
    
    {



        if (eat.action.WasPressedThisFrame())
        {
            if(eatCd <= 0)
            {
            animator.SetTrigger("eat");
            eatScript.attack();   
            animator.SetBool("IsEating",true);
            eatCd =0.4f;            
            }
        }
        eatCd -= Time.deltaTime * Spd;
        if(eatCd <= 0)
        {
            animator.SetBool("IsEating",false);
        }

        _moveDirection = move.action.ReadValue<Vector2>().x;
 
         }

    private void FixedUpdate()

    {
            //    rb.MoveRotation(Mathf.MoveTowardsAngle(
            // rb.rotation,
            // 0f,
            // rotationSpeed * Time.fixedDeltaTime));


        
        if (knock == true)
        {
            rb.linearVelocityX += _moveDirection * moveSpeed/5*Time.deltaTime;
            _knock(_dir);

        }
        else
        {
            rb.linearVelocityX = _moveDirection * moveSpeed;

        }
        if(rb.linearVelocityX < 0)
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x,-180,transform.rotation.z);
        }
        else if(rb.linearVelocityX > 0)
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x,0,transform.rotation.z);

        }
        
            animator.SetFloat("speed",Mathf.Abs(rb.linearVelocityX));





    }
 
    void LateUpdate()
    {





    }
    public void knockSet(float dir)
    {
        knock = true;
        _dir = dir;
        

    }
    public void _knock(float dir)
    {
        if (dir == -1)
        {
        if (rigidbody2D.linearVelocityX > -20)
        {
            knock = false;
        }
        }
        else if (dir == 1)
        {
        if (rigidbody2D.linearVelocityX < 20)
        {
            knock = false;
        }
        }
    }


}
