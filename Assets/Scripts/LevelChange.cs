using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelChange : MonoBehaviour
{
    public string scene;

    void OnTriggerEnter2D(Collider2D other) {
        Debug.Log("collision detected");
        if (other.tag == "Player") {
            SceneManager.LoadScene(scene);
            Debug.Log("detected as a player");
        } else {
            Debug.Log("not detected as a player");
        }
    }
}
