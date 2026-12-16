using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueWrite : MonoBehaviour
{
    public TMP_Text textBox;
    public float delay = 0.1f;
    public string fullText;

    public IEnumerator Write(){
        for (int i = 0; i < fullText.Length+1; i++){
            textBox.text = fullText.Substring(0,i);
            yield return new WaitForSeconds(delay);
        }
    }
}
