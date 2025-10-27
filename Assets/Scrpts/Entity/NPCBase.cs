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

        if (hit != null)
        {
            if (!isPlayerInRange)
            {
                isPlayerInRange = true;
                playerTransform = hit.transform;
                ShowInteractUI(true);
            }
        }
        else
        {
            if (isPlayerInRange)
            {
                isPlayerInRange = false;
                playerTransform = null;
                ShowInteractUI(false);
            }
        }
    }

    protected void ShowInteractUI(bool state)
    {
        if (interactUI != null)
            interactUI.SetActive(state);
    }

    // 🔹 실제 상호작용 (자식 클래스에서 override)
    protected virtual void Interact()
    {
        Debug.Log($"{gameObject.name}와 상호작용!");
    }

    // 🔹 Scene에서 범위 표시
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
