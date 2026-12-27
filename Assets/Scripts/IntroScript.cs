using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class IntroScript : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public DialogueSO dialogueSO;
    public AudioSource audioSource;
    public AudioClip boom;
    //public AudioClip click;
    public DialogueWrite dialogueWrite;
    public DialogueManager dialogueManager;
    public string nextScene;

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
                if (dialogueManager.dialogueIndex == dialogueSO.lines.Length) {
                    SceneManager.LoadScene(nextScene);
                } else {
                    //audioSource.clip = click;
                    //audioSource.Play();
                    DialogueManager.Instance.AdvanceDialogue();
                }
            } else {
                DialogueManager.Instance.StartDialogue(dialogueSO);
                //audioSource.clip = click;
                //audioSource.Play();
            }
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            dialogueWrite.done=true;
        }
    }
}
