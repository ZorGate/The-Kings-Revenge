using UnityEngine;

public class Graveyard : MonoBehaviour
{

    public PlayerController playerController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController.inAnimation = true;
        playerController.animator.Play("Wakeup");
    }

    // Update is called once per frame
    void Update()
    {
        if ((playerController.animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1) && (playerController.inAnimation = true)) {
            playerController.inAnimation = false;
            playerController.animator.Play("Idle Side");
        }
    }
}
