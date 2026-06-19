using UnityEngine;

public class LogoPulse : MonoBehaviour
{
    public float speed = 2f;
    public float scaleAmount = 0.05f;

    private Vector3 startScale;

    private void Start()
    {
        startScale = transform.localScale;
    }

    private void Update()
    {
        float scale = 1 + Mathf.Sin(Time.time * speed) * scaleAmount;
        transform.localScale = startScale * scale;
    }
}