using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelChange : MonoBehaviour
{
    public string scene;
    public Transform playerTransform;
    public CapsuleCollider2D playerCollider;
    public bool xExit;
    public bool yExit;
    public float exitPosX;
    public float exitPosY;
    public bool movDir;
    public float enterX;
    public float enterY;

    public static bool movementDir;
    public static float exitX;
    public static float exitY;

    void OnTriggerEnter2D(Collider2D other) {
        if (other == playerCollider) {
            movementDir = movDir;
            if (xExit) {
                exitX = enterX + playerTransform.position.x - exitPosX;
                exitY = 0;
            }
            if (yExit) {
                exitY = enterY + playerTransform.position.y - exitPosY;
                exitX = 0;
            }
            SceneManager.LoadScene(scene);
        } else {
        }
        
    }
}
