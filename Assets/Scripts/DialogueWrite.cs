using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueWrite : MonoBehaviour
{
    public TMP_Text textBox;
    public float delay = 0.1f;
    public string fullText;
    public bool done = true;
    public string newText;

    public AudioSource audioSource;
    public AudioClip speechAudio;

    public void Write() {
        newText = "";

        if (WriteCoroutine() != null) {
            StopCoroutine(WriteCoroutine());
        }
        string[] splitText = fullText.Split(" ");
        int lineLength = 0;
        for (int i = 0; i < splitText.Length; i++) { //for each word in splittext
            if (lineLength + splitText[i].Length < 24) { //if the total line's length with the next word and a space is 24 or less
                newText += splitText[i] + " "; //add the next word and a space to newText
                lineLength = newText.Length % 24;
            } else {
                for (int j = 24 - lineLength; j >= 1; j--) {
                    newText += " ";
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
            if (i > 0) {
                if (!(newText[i-1] == ' ' && newText[i] == ' ')) {
                    if (newText[i-1] != ' ' && audioSource != null) {
                        audioSource.clip = speechAudio;
                        audioSource.Play();
                    }
                    yield return new WaitForSeconds(delay);
                }
            } else {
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