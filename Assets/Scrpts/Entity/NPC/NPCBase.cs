using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPCBase : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRadius = 2.5f;
    [SerializeField] private LayerMask playerLayer;

    [Header("UI Settings")]
    [SerializeField] private GameObject interactUI;

    protected bool isPlayerInRange = false;
    private Transform playerTransform;

    protected virtual void Update()
    {
        DetectPlayer();

        if (isPlayerInRange && Input.GetKeyDown(KeyCode.F))
        {
            Interact();
        }
    }

    private void DetectPlayer()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRadius, playerLayer);
        bool detected = hit != null;

        if (detected != isPlayerInRange)
        {
            isPlayerInRange = detected;
            playerTransform = detected ? hit.transform : null;
            ShowInteractUI(detected);
        }
    }

    protected void ShowInteractUI(bool state)
    {
        if (interactUI != null)
            interactUI.SetActive(state);
    }

    protected virtual void Interact()
    {
        Debug.Log($"{gameObject.name}와 상호작용");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
