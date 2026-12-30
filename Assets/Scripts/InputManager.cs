using UnityEngine;

public class InputManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(this);
    }

    public static bool X() {
        return Input.GetKey(KeyCode.X);
    }

    public static bool Z() {
        return Input.GetKey(KeyCode.Z);
    }
    
    public static bool Left() {
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) {
            return true;
        } else {
            return false;
        }
    }

    public static bool Right() {
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) {
            return true;
        } else {
            return false;
        }
    }

    public static bool Up() {
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) {
            return true;
        } else {
            return false;
        }
    }

    public static bool Down() {
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) {
            return true;
        } else {
            return false;
        }
    }
}
