using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class RunningMan_rtan : NPCBase
{
    [SerializeField][TextArea] private string dialogue;



    protected override void Interact()
    {
        Debug.Log("Flex_rtan interacted with. Dialogue: " + dialogue);
    }
}
