using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public class IntroScript : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public DialogueSO dialogueSO;
    public AudioSource audioSource;
    public AudioClip boom;
    public AudioClip click;
    public DialogueWrite dialogueWrite;
    public DialogueManager dialogueManager;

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
        if (dialogueWrite.done & Input.GetKeyDown(KeyCode.Z)) {
            if (dialogueManager.isDialogueActive) {
                if (dialogueManager.dialogueIndex == 13) {
                    SceneManager.LoadScene("ChooseName");
                } else {
                    audioSource.clip = click;
                    audioSource.Play();
                    DialogueManager.Instance.AdvanceDialogue();
                }
            } else {
                DialogueManager.Instance.StartDialogue(dialogueSO);
                audioSource.clip = click;
                audioSource.Play();
            }
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            dialogueWrite.done=true;
        }
    }
}
