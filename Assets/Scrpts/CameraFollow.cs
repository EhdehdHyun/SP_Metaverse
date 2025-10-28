using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 0.125f; //카메라가 따라가는 속도 일단 기본 값으로 0.125를 지정함
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10); //카메라와 타겟 간의 오프셋

    [SerializeField] private Vector2 minBounds; //카메라가 이동할 수 있는 최소 좌표
    [SerializeField] private Vector2 maxBounds; //카메라가 이동할 수 있는 최대 좌표
    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        float ClampedX = Mathf.Clamp(smoothedPosition.x, minBounds.x, maxBounds.x);
        float ClampedY = Mathf.Clamp(smoothedPosition.y, minBounds.y, maxBounds.y);

        transform.position = new Vector3(ClampedX, ClampedY, smoothedPosition.z);
    }
}
