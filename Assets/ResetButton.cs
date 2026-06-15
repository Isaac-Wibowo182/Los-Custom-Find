using UnityEngine;

public class ResetObject : MonoBehaviour
{
    Vector3 startScale;
    Quaternion startRotation;

    void Start()
    {
        startScale = transform.localScale;
        startRotation = transform.rotation;
    }

    public void ResetTransform()
    {
        transform.localScale = startScale;
        transform.rotation = startRotation;
    }
}