using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }
    //public enum MoveState
    //{
    //    idle, move, walk, jump
    //}

    //private MoveState currentMoveState = MoveState.idle;
    public bool isDashing = false;
    private bool dashTriggered = false;

    public Rigidbody2D playerRB;

    public float accelerationTime;
    public float decelerationTime;
    private float acceleration;
    private float dashAcceleration;
    public float dashAccelerationTime;
    private float deceleration;
    public float maxSpeed;
    public float dashSpeed;
    //storing last direction character was facing
    private FacingDirection lastFacingDirection = FacingDirection.right;

    public float groundCheckDistance;
    public LayerMask groundMask;
    private float time = 0;
    public float dashDuration;

    // Start is called before the first frame update
    void Start()
    {
        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;
        dashAcceleration = dashSpeed / dashAccelerationTime;
    }

    private void FixedUpdate()
    {
        Vector2 playerInput = new Vector2();
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput.x += 1f;
        } else if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput.x -= 1f;
        }
        MovementUpdate(playerInput);
    }
    // Update is called once per frame
    void Update()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            dashTriggered = true;
            isDashing = true;
        }
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 currentVelocity = playerRB.linearVelocity;
        if (!isDashing)
        {
            currentVelocity = WalkUpdate(playerInput, currentVelocity);
        } else if (isDashing)
        {
            if (dashTriggered)
            {
                if(lastFacingDirection == FacingDirection.left)
                {
                    currentVelocity.x = -dashSpeed;
                } else
                {
                    currentVelocity.x = dashSpeed;
                }
                dashTriggered = false;
            }
            
            time += Time.deltaTime;
            if(time > dashDuration)
            {
                isDashing = false;
                time = 0;
            }
        }        

        playerRB.linearVelocity = currentVelocity;
    }


    private Vector2 WalkUpdate(Vector2 currentVelocity, Vector2 playerInput)
    {
        if (playerInput.x != 0)
        {
            currentVelocity.x += playerInput.x * acceleration * Time.deltaTime;
        }
        else
        {
            //player not pressing keys, decelerate
            float changInVelocity = Mathf.Sign(currentVelocity.x) * deceleration * Time.deltaTime;
            //if change in velocity switch directions, then stop
            if (Mathf.Abs(changInVelocity) > Mathf.Abs(currentVelocity.x))
            {
                currentVelocity.x = 0;
            }
            else
            {
                //else, decelerate as normal
                currentVelocity.x -= changInVelocity;
            }
        }

        if (Mathf.Abs(currentVelocity.x) > maxSpeed)
        {
            currentVelocity.x = maxSpeed * Mathf.Sign(currentVelocity.x);
        }
        return currentVelocity;
    }

    public bool IsWalking()
    {

        return playerRB.linearVelocity.x != 0;
    }
    public bool IsGrounded()
    {
        bool isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundMask);
        //Debug.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance, Color.red);

        return isGrounded;
    }

    public FacingDirection GetFacingDirection()
    {
        if(playerRB.linearVelocityX > 0)
        {
            lastFacingDirection = FacingDirection.right;
        } else if (playerRB.linearVelocityX < 0)
        {
            lastFacingDirection = FacingDirection.left;
        }
        return lastFacingDirection;
        
    }
}
