using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "ActorSO", menuName = "Dialogue/NPC")]
public class ActorSO : ScriptableObject {
    public string actorname;
    public Sprite portrait;
    public Sprite dialogueBox;
    public Color textColor;
    //public Animator animator;
}
