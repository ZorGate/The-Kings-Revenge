using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI References")]
    public Image portrait;
    //public TMP_Text dialogue;
    public bool isDialogueActive;
    public CanvasGroup canvasGroup;
    public PlayerController playerController;
    public DialogueWrite dialogueWrite;

    private DialogueSO currentDialogue;
    private int dialogueIndex;

    private void Start()
    {
        //gameObject.SetActive(false);
    }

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
        playerController.canMove = false;
        playerController.horizontal = 0;
        playerController.vertical = 0;
        playerController.animator.SetFloat("horizontal", 0);
        playerController.animator.SetFloat("vertical", 0);
        playerController.rb.simulated = false;
        currentDialogue = dialogueSO;
        dialogueIndex = 0;
        isDialogueActive = true;
        ShowDialogue();
    }

    private void ShowDialogue() {
        DialogueLine line = currentDialogue.lines[dialogueIndex];
        portrait.sprite = line.speaker.portrait;
        dialogueWrite.fullText = line.text;
        dialogueWrite.StartCoroutine(dialogueWrite.Write());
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
        playerController.canMove = true;
        playerController.rb.simulated = true;
    }
}
