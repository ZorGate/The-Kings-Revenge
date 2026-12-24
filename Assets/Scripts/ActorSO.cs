using UnityEngine;

[CreateAssetMenu(fileName = "ActorSO", menuName = "Dialogue/NPC")]
public class ActorSO : ScriptableObject {
    public string actorname;
    public Sprite portrait;
    public Sprite dialogueBox;
    public Color textColor;
    //public Animator animator;
}