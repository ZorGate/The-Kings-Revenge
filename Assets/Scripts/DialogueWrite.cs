using System;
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
    public string[] split; //remove later
    public string newText; //remove later

    public void Write() {
        newText = "";

        if (WriteCoroutine() != null) {
            StopCoroutine(WriteCoroutine());
        }
        string[] splitText = fullText.Split(" ");
        split = splitText;  //remove later
        int lineLength = 0;
        for (int i = 0; i < splitText.Length; i++) { //for each word in splittext
            if (lineLength + splitText[i].Length < 24) { //if the total line's length with the next word and a space is 24 or less
                newText += splitText[i] + " "; //add the next word and a space to newText
                lineLength = newText.Length;
                Debug.Log("linelength;" + lineLength);
            } else {
                Debug.Log("else conditional"); //remove later
                for (int j = 24 - (lineLength); j > 0; j--) {
                    newText += " ";
                    Debug.Log("added whitespace"); //remove later
                }
                lineLength = 0;
                newText += splitText[i] + " ";
            }
        }
        StartCoroutine(WriteCoroutine());
    }

    public IEnumerator WriteCoroutine(){
        done = false;
        for (int i = 0; i < newText.Length; i++){
            textBox.text = "<mspace=40>" + newText.Substring(0,i);
            if (newText[i] != ' ') {
                yield return new WaitForSeconds(delay);
            }
            if (done) {
                break;
            }
        }
        textBox.text = "<mspace=40>" + newText;
        done = true;
    }    
}