using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class NameSelection : MonoBehaviour
{
    public TMP_Text nameText;

    public TMP_Text[] letters;

    public int index = 0;

    public static new string name = "Chara";

    string upperAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    //string lowerAlphabet = "abcdefghijklmnopqrstuvwxyz";

    void Start() {
        name =  "";
    }

    // Update is called once per frame
    void Update()
    {
        nameText.text = "<mspace=60>" + name;

        foreach (TMP_Text letter in letters) {
            letter.color = Color.white;
        }

        letters[index].color = Color.yellow;

        if (Input.GetKeyDown(KeyCode.RightArrow)) {
            if (index == 26){
                index = 0;
            } else {
                index++;
            }
        } else if (Input.GetKeyDown(KeyCode.LeftArrow)) {
            if (index == 0) {
                index = 26;
            } else {
                index--;
            }
        } else if (Input.GetKeyDown(KeyCode.DownArrow)) {
            if (index < 20) {
                index += 7;
            } else if (index == 20) {
                index += 6;
            }
        } else if (Input.GetKeyDown(KeyCode.UpArrow) && index > 6) {
            index -= 7;
        }

        if (name.Length < 9) {
            if (Input.GetKeyDown(KeyCode.Z)) {
                if (index == 26) {
                    if (name.Length != 0) {
                        Debug.Log("length: " + name.Length);
                        Graveyard.firstTime = true;
                        SceneManager.LoadScene("Intro2");
                    }
                } else {
                    name += upperAlphabet[index];
                }
            }
        } 
        if (name.Length != 0) {
            if(Input.GetKeyDown(KeyCode.X)) {
                name = name.Substring(0,name.Length-1);
            }
        }
    }
}
