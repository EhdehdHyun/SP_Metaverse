using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : BaseController
{
    private Camera maincamera;

    protected override void Start()
    {
        base.Start();
        maincamera = Camera.main;
    }

    /*void Update()
    {
        Vector2 moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        animHandler.Move(moveInput, isRunning);
    }*/

    protected override void HandleAction()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        movementDirection = new Vector2(horizontal, vertical).normalized;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        if (animHandler != null)
        {
            animHandler.Move(movementDirection, isRunning);
        }

        if (characterRenderer != null)
        {
            if (movementDirection.x < 0)
            {
                characterRenderer.flipX = true;
            }
            else if (movementDirection.x > 0)
            {
                characterRenderer.flipX = false;
            }
        }

        float moveSpeed = isRunning ? 8f : 5f;
        _rigidbody.velocity = movementDirection * moveSpeed;

        Vector2 mousePosition = Input.mousePosition;
        Vector2 worldPos = maincamera.ScreenToWorldPoint(mousePosition);
        lookDirection = (worldPos - (Vector2)transform.position);

        if (lookDirection.magnitude < .9f)
        {
            lookDirection = Vector2.zero;
        }
        else
        {
            lookDirection = lookDirection.normalized;
        }
    }
}
