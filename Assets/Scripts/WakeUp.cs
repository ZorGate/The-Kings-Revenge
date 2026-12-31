using UnityEngine;

public class WakeUp : MonoBehaviour
{

    public PlayerController playerController;

    public static bool firstTime = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (firstTime) {
            firstTime = false;
            playerController.inAnimation = true;
            playerController.animator.Play("Wakeup");
            playerController.vertical = 0;
            playerController.horizontal = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (((playerController.animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1) && playerController.inAnimation) || (Input.GetKey(KeyCode.X) && playerController.inAnimation)) {
            playerController.inAnimation = false;
            playerController.animator.Play("Idle Side");
        }
    }
}
