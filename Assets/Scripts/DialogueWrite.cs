using System.Collections;
using TMPro;
using Unity.Tutorials.Editor.Paragraphs;
using UnityEngine;
using UnityEngine.UI;

public class DialogueWrite : MonoBehaviour
{
    public TMP_Text textBox;
    public float delay = 0.1f;
    public string fullText;
    public bool done = true;
    //remove these later
    public string[] splitText;
    public int length;
    public int index;
    public string newT;
    //

    public void Write() {
        if (WriteCoroutine() != null) {
            StopCoroutine(WriteCoroutine());
        }
        splitText = fullText.Split(" ");
        int lineLength = 0;
        string newText = "";
        for (int i = 0; i < splitText.Length; i++) {
            //remove later
            length = splitText.Length;
            index = i;
            //
            if (lineLength + splitText.GetLength(i) + 1 <= 26) { //if the total line's length with the next word is less than or equal to 26
                newText = newText + " " + splitText[i]; //add the next word to newText
                lineLength = lineLength + splitText.GetLength(i) + 1;
            } else {
                for (int j = 26 - (lineLength + splitText.GetLength(i)); j > 0; j--) {
                    newText = newText + " ";
                }
            }
            newT = newText;
        }
        StartCoroutine(WriteCoroutine());
    }

    public IEnumerator WriteCoroutine(){
        done = false;
        for (int i = 0; i < fullText.Length+1; i++){
            textBox.text = fullText.Substring(0,i);
            yield return new WaitForSeconds(delay);
            if  (Input.GetKeyDown(KeyCode.X)) {
                break;
            }
        }
        textBox.text = fullText;
        done = true;
    }

    
}