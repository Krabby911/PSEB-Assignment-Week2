using UnityEngine;

public class ScalingObstacle : MonoBehaviour
{
    [SerializeField] private bool animationEnabled = true;
    [SerializeField] private float minScale = 1f;
    [SerializeField] private float maxScale = 5f;
    [SerializeField] private float scaleSpeed = 1f;

    private bool growing = true;
    private float currentScale;

    void Start()
    {
        currentScale = minScale;
        transform.localScale = Vector3.one * currentScale;
    }

    void OnValidate()
    {
        minScale = Mathf.Max(0.01f, minScale);
        if (maxScale <= minScale) maxScale = minScale + 0.1f;
        scaleSpeed = Mathf.Max(0.01f, scaleSpeed);
    }

    void Update()
    {
        if (!animationEnabled) return;

        if (growing)
        {
            currentScale += scaleSpeed * Time.deltaTime;
            if (currentScale >= maxScale)
            {
                currentScale = maxScale;
                growing = false;
            }
        }
        else
        {
            currentScale -= scaleSpeed * Time.deltaTime;
            if (currentScale <= minScale)
            {
                currentScale = minScale;
                growing = true;
            }
        }

        transform.localScale = Vector3.one * currentScale;
    }
}