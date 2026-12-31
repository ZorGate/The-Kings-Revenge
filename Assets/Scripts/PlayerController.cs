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

        firstFrameDone = false;
    }

    void Update()
    {
        if (firstFrameDone) {
            if (!inAnimation) {
                if (Input.GetKey(KeyCode.RightArrow)) {
                    horizontal = 1;
                } else if (Input.GetKey(KeyCode.LeftArrow)) {
                    horizontal = -1;
                } else {
                    horizontal = 0;
                }
                if (Input.GetKey(KeyCode.UpArrow)) {
                    vertical = 1;
                } else if (Input.GetKey(KeyCode.DownArrow)) {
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
