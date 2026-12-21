using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager2 : MonoBehaviour
{
    public static DialogueManager2 Instance;

    [Header("UI References")]
    public Sprite textBox;
    public bool isDialogueActive;
    public CanvasGroup canvasGroup;
    public DialogueWrite dialogueWrite;

    private DialogueSO currentDialogue;
    private int dialogueIndex;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(gameObject);
        }
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void StartDialogue(DialogueSO dialogueSO){
        currentDialogue = dialogueSO;
        dialogueIndex = 0;
        isDialogueActive = true;
        ShowDialogue();
    }

    private void ShowDialogue() {
        DialogueLine line = currentDialogue.lines[dialogueIndex];
        textBox = line.speaker.dialogueBox;
        dialogueWrite.fullText = line.text;
        dialogueWrite.Write();
        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        dialogueIndex++;
    }

    public void AdvanceDialogue() {
        if (dialogueIndex < currentDialogue.lines.Length) {
            ShowDialogue();
        } else
        {
            EndDialogue();
        }
    }

    public void EndDialogue()
    {
        dialogueIndex = 0;
        isDialogueActive = false;
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}