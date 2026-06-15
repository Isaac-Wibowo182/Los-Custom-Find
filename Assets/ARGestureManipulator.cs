using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ARGestureManipulator : MonoBehaviour
{
    [Header("Scale Settings")]
    public float scaleSpeed = 0.001f;
    public float minScale = 0.05f;
    public float maxScale = 1.0f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 0.5f;
    
    void Update()
    {
        if (Input.touchCount == 1)
        {
            HandleOneFingerRotation();
        }

        if (Input.touchCount == 2)
        {
            HandleScale();
            HandleTwoFingerRotation();
        }
    }

    void HandleOneFingerRotation()
    {
        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Moved)
        {
            float rotationX = touch.deltaPosition.x * rotationSpeed;

            transform.Rotate(0, -rotationX, 0);
        }
    }

    void HandleScale()
    {
        Touch touch0 = Input.GetTouch(0);
        Touch touch1 = Input.GetTouch(1);
        
        Vector2 touch0PrevPos = touch0.position - touch0.deltaPosition;
        Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;

        float prevTouchDeltaMag = (touch0PrevPos - touch1PrevPos).magnitude;
        float touchDeltaMag = (touch0.position - touch1.position).magnitude;
        
        float deltaMagnitudeDiff = touchDeltaMag - prevTouchDeltaMag;

        Vector3 newScale = transform.localScale + Vector3.one * deltaMagnitudeDiff * scaleSpeed;

        float clampedScale = Mathf.Clamp(newScale.x, minScale, maxScale);
        transform.localScale = Vector3.one * clampedScale;
    }
    
    void HandleTwoFingerRotation()
    {
        Touch touch0 = Input.GetTouch(0);
        Touch touch1 = Input.GetTouch(1);

        Vector2 touch0PrevPos = touch0.position - touch0.deltaPosition;
        Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;

        Vector2 prevDir = touch0PrevPos - touch1PrevPos;
        Vector2 currDir = touch0.position - touch1.position;

        float angleDelta = Vector2.SignedAngle(prevDir, currDir);

        transform.Rotate(Vector3.up, -angleDelta * rotationSpeed);
    }
    
}