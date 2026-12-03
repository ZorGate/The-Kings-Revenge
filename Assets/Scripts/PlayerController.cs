using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {
    //Declare variables
    public float speed = 5;
    public Rigidbody2D rb;

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal"); //right button returns +1, left button returns -1, neither returns 0
        float vertical = Input.GetAxis("Vertical"); //up button returns +1, down button returns -1, neither returns 0
        rb.linearVelocity = new Vector2(horizontal, vertical); //sets the velocity for that tick to the 2 values found above
    }   
}
