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

    public void Write() {
        if (WriteCoroutine() != null) {
            StopCoroutine(WriteCoroutine());
        }
        string[] splitText = fullText.Split(" ");
        int lineLength = 0;
        string newText = "";
        for (int i = 0; i < splitText.Length; i++) {
            if (lineLength + splitText[i].Length <= 23) { //if the total line's length with the next word is less than or equal to 26
                newText = newText + splitText[i] + " "; //add the next word to newText
                lineLength = newText.Length;
            } else {
                for (int j = 24 - (lineLength + splitText[i].Length); j > 0; j--) {
                    newText = newText + " ";
                }
            }
        }
        StartCoroutine(WriteCoroutine());
    }

    public IEnumerator WriteCoroutine(){
        done = false;
        for (int i = 0; i < fullText.Length+1; i++){
            textBox.text = "<mspace=40>" + fullText.Substring(0,i);
            yield return new WaitForSeconds(delay);
            if (done) {
                break;
            }
        }
        textBox.text = "<mspace=40>" + fullText;
        done = true;
    }

    
}