using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class ObjectScale : MonoBehaviour
{
    public float zoomSpeed = 0.01f;
    public float minScale = 0.5f;
    public float maxScale = 3f;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Update()
    {
        if (Touch.activeTouches.Count == 2)
        {
            var touch1 = Touch.activeTouches[0];
            var touch2 = Touch.activeTouches[1];

            Vector2 prevTouch1 = touch1.screenPosition - touch1.delta;
            Vector2 prevTouch2 = touch2.screenPosition - touch2.delta;

            float prevMagnitude = (prevTouch1 - prevTouch2).magnitude;
            float currentMagnitude = (touch1.screenPosition - touch2.screenPosition).magnitude;
            float difference = currentMagnitude - prevMagnitude;

            Vector3 newScale = transform.localScale + Vector3.one * difference * zoomSpeed;

            newScale.x = Mathf.Clamp(newScale.x, minScale, maxScale);
            newScale.y = Mathf.Clamp(newScale.y, minScale, maxScale);
            newScale.z = Mathf.Clamp(newScale.z, minScale, maxScale);

            transform.localScale = newScale;
        }
    }
}