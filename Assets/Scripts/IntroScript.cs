using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class IntroScript : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public TMP_Text text;
    public UnityEngine.UI.Image textBox;
    public Sprite whiteBox;
    public Sprite greenBox;
    public AudioSource audioSource;
    public AudioClip boom;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasGroup.alpha = 0;
        audioSource.clip = boom;
        audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
