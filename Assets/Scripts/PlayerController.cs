using System;
using UnityEngine;


public class PlayerController : MonoBehaviour {
    //Declare variables
    public float speed = 3;
    public int facing = 1;
    public Boolean canMove = true;
    public Rigidbody2D rb;
    public Animator animator;
    public bool inAnimation;

    public float horizontal = 0;
    public float vertical = 0;

    private bool firstFrameDone;

    void Start() {
        if (LevelChange.exitX != 0) {
            rb.MovePosition(new Vector2(LevelChange.exitX, 0));
            /*if (LevelChange.movementDir) {
                //animator.Play("Idle Front");
                vertical = 1;
                horizontal = 0;
            } else {
                //animator.Play("Idle Back");
                vertical = -1;
                horizontal = 0;
            }*/
        }
        if (LevelChange.exitY != 0) {
            Debug.Log("exit y value detected");
            rb.MovePosition(new Vector2(0, LevelChange.exitY));
            /*if (LevelChange.movementDir)
            {
                //same as levelchange.exitx ^^^ but remember to code this later
            } else
            {
                //
            }*/
        }
        firstFrameDone = false;
    }

    void Update()
    {
        if (firstFrameDone) {
            if (!inAnimation) {
                if (InputManager.Right()) {
                    horizontal = 1;
                } else if (InputManager.Left()) {
                    horizontal = -1;
                } else {
                    horizontal = 0;
                }
                if (InputManager.Up()) {
                    vertical = 1;
                } else if (InputManager.Down()) {
                    vertical = -1;
                } else {
                    vertical = 0;
                }

                if (canMove == true) {
                    animator.SetFloat("horizontal", Mathf.Abs(horizontal));
                    animator.SetFloat("vertical", vertical);

                    rb.linearVelocity = new Vector2(horizontal*speed, vertical*speed); //sets the velocity for that tick to the 2 values found above multiplied by speed

                    if (horizontal > 0 && transform.localScale.x < 0 || horizontal < 0 && transform.localScale.x > 0) {
                        flipX();
                    }
                }
            }
        } else {
            firstFrameDone = true;
        }
    }

    void flipX()
    {
        facing *= -1;
        transform.localScale = new Vector2(transform.localScale.x * -1, 1); 
    }
}
