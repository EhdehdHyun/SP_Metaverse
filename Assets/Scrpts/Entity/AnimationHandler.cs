using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
    private static readonly int IsMoving = Animator.StringToHash("IsMove");
    private static readonly int IsRunning = Animator.StringToHash("IsRun");
    private static readonly int Direction = Animator.StringToHash("Direction");

    protected Animator animator;

    protected virtual void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    public void Move(Vector2 direction, bool isRunning)
    {
        animator.SetBool(IsMoving, direction.magnitude > 0.5f);
        animator.SetBool(IsRunning, isRunning);

        if (direction.magnitude > 0.5f)
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                animator.SetInteger(Direction, 1);
            }
            else if (direction.y > 0)
            {
                animator.SetInteger(Direction, 2);
            }
            else
            {
                animator.SetInteger(Direction, 0);
            }
        }
    }
}
