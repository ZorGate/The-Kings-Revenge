using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI References")]
    public Image portrait;
    public Image textBox;
    public bool isDialogueActive;
    public CanvasGroup canvasGroup;
    public PlayerController playerController;
    public DialogueWrite dialogueWrite;
    public WobblyText wobblyText;
    public int dialogueIndex;

    private DialogueSO currentDialogue;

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
        if (playerController != null) {
            playerController.canMove = false;
            playerController.horizontal = 0;
            playerController.vertical = 0;
            playerController.animator.SetFloat("horizontal", 0);
            playerController.animator.SetFloat("vertical", 0);
            playerController.rb.simulated = false;
        }
        currentDialogue = dialogueSO;
        dialogueIndex = 0;
        isDialogueActive = true;
        ShowDialogue();
    }

    private void ShowDialogue() {
        DialogueLine line = currentDialogue.lines[dialogueIndex];
        if (line.shaky) {
            wobblyText.enableWobble = true;
        } else {
            wobblyText.enableWobble = false;
        }
        if (line.speaker.dialogueBox != null) {
            textBox.enabled = true;
            textBox.sprite = line.speaker.dialogueBox;
        } else {
            textBox.enabled = false;
        }
        if (line.speaker.portrait != null) {
            portrait.enabled = true;
            portrait.sprite = line.speaker.portrait;
        } else {
            if (portrait != null) {
                portrait.enabled = false;
            }
        }
        dialogueWrite.textBox.color = line.speaker.textColor;
        dialogueWrite.fullText = line.text.Replace("$name", NameSelection.name);
        dialogueWrite.Write();
        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        dialogueIndex++;
    }

    public void AdvanceDialogue() {
        if (dialogueIndex < currentDialogue.lines.Length) {
            ShowDialogue();
        } else {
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
        if (playerController != null) {
            playerController.canMove = true;
            playerController.rb.simulated = true;
        }
    }
}