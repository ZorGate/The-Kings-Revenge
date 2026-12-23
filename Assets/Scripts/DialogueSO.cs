using UnityEngine;

[CreateAssetMenu(fileName = "DialogueSO", menuName = "Dialogue/DialogueNode")]
public class DialogueSO : ScriptableObject {
    public DialogueLine[] lines;
}

[System.Serializable]
public class DialogueLine {
    public ActorSO speaker;

    public bool shaky;

    //public string animation;
    
    [TextArea(1,3)] public string text;

}