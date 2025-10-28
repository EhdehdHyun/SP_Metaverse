using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coffee_rtan : NPCBase
{
    [SerializeField][TextArea] private string dialogue;

    protected override void Interact()
    {
        //DialogueManager.Instance.StartDialogue(dialogue);
        Debug.Log("Flex_rtan interacted with. Dialogue: " + dialogue);
    }
}