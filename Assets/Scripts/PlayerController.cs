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

    void Update()
    {
        if (!inAnimation) {
            horizontal = Input.GetAxisRaw("Horizontal"); //right button returns +1, left button returns -1, neither returns 0
            vertical = Input.GetAxisRaw("Vertical"); //up button returns +1, down button returns -1, neither returns 0

            if (canMove == true) {
                animator.SetFloat("horizontal", Mathf.Abs(horizontal));
                animator.SetFloat("vertical", vertical);

                rb.linearVelocity = new Vector2(horizontal*speed, vertical*speed); //sets the velocity for that tick to the 2 values found above multiplied by speed

                if (horizontal > 0 && transform.localScale.x < 0 || horizontal < 0 && transform.localScale.x > 0) {
                    flipX();
                }
            }
        }
    }

    void flipX()
    {
        facing *= -1;
        transform.localScale = new Vector2(transform.localScale.x * -1, 1); 
    }
}
