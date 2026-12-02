using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {
    //Declare variables
    public float speed;
    private bool isMoving;
    private Vector2 input;

    private void Update(){
        if (!isMoving) {
            input.x = Input.GetAxisRaw("Horizontal"); //left, right
            input.y = Input.GetAxisRaw("Vertical"); //up, down

            if (input != Vector2.zero)
            {
                var targetPos = transform.position; //new variable that stores a position
                targetPos.x += input.x;
                targetPos.y += input.y;

                StartCoroutine(Move(targetPos));
            }
        }
    }

    IEnumerator Move(Vector3 targetPos)
    {
        isMoving = true;

        while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon) { //while there's any movement at all
            targetPos = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
            yield return null;
        }
        transform.position = targetPos;
        isMoving = false;
    }
}
