using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [SerializeField] private bool movementEnabled = true;
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float moveSpeed = 2f;

    private bool movingToB = true;

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogWarning(name + ": assign both endpoints.", this);
            movementEnabled = false;
            return;
        }
        transform.position = pointA.position;
    }

    void OnValidate()
    {
        moveSpeed = Mathf.Max(0.01f, moveSpeed);
    }

    void Update()
    {
        if (!movementEnabled) return;

        Vector3 target = movingToB ? pointB.position : pointA.position;
        transform.position = Vector3.MoveTowards(
            transform.position, target, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            movingToB = !movingToB;
        }
    }
}