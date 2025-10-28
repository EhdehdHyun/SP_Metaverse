using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasRotationLock : MonoBehaviour
{
    private Quaternion originalRotation;

    void Start()
    {
        // 시작 시 회전값 저장
        originalRotation = transform.rotation;
    }

    void LateUpdate()
    {
        // 회전값을 계속 원래 상태로 되돌림
        transform.rotation = originalRotation;
    }
}
