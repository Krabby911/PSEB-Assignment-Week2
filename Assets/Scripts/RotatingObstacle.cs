using UnityEngine;

public class RotatingObstacle : MonoBehaviour
{
    [SerializeField] private bool rotationEnabled = true;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    [SerializeField] private float rotationSpeed = 90f; // degrees per second
   

    void OnValidate()
    {
        rotationSpeed = Mathf.Max(0.01f, rotationSpeed);
        if (rotationAxis == Vector3.zero) rotationAxis = Vector3.up;
    }

    void Update()
    {
        if (!rotationEnabled) return;
        transform.Rotate(rotationAxis.normalized, rotationSpeed * Time.deltaTime, Space.Self);
    }
    
}