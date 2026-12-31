using System;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelChange : MonoBehaviour
{
    public Rigidbody2D playerRigidBody;
    public CapsuleCollider2D playerCollider;
    public Collider2D targetCollider;
    public int offsetX;
    public int offsetY;
    public Collider2D targetConfiner;
    public CinemachineConfiner2D cinemachineConfiner;

    void OnTriggerEnter2D(Collider2D trigger) {
        if (trigger == playerCollider) {
            playerRigidBody.MovePosition(new Vector2(targetCollider.transform.position.x + offsetX, targetCollider.transform.position.y + offsetY));
            cinemachineConfiner.BoundingShape2D = targetConfiner;
        }
    }
}
