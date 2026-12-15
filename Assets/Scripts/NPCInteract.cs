using System;
using UnityEngine;

public class NPCInteract : MonoBehaviour
{
    public GameObject fox;

    public DialogueSO dialogueSO;
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z) & Vector2.Distance(transform.position, fox.transform.position) < 2) {
            if (DialogueManager.Instance.isDialogueActive) {
                DialogueManager.Instance.AdvanceDialogue();
            } else {
                DialogueManager.Instance.StartDialogue(dialogueSO);
            }
        }
    }
}
