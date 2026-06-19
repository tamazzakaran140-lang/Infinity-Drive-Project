using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Rigidbody carRb;
    private Vector3 currentOffset;

    public Vector3 forwardOffset = new Vector3(0, 3, -6);
    public Vector3 backwardOffset = new Vector3(0, 3, 6);

    public float smoothTime = 0.15f;
    public float rotationSmoothSpeed = 5f;
    public float lookHeight = 2f;

    private Vector3 velocity = Vector3.zero;
    void Start()
    {
        currentOffset = forwardOffset;
    }

    void LateUpdate()
    {
        if (target == null || carRb == null) return;

        float dot = Vector3.Dot(carRb.linearVelocity, target.forward);

        Vector3 targetOffset = currentOffset;

        if (dot > 0.5f)
            targetOffset = forwardOffset;
        else if (dot < -0.5f)
            targetOffset = backwardOffset;

        currentOffset = Vector3.Lerp
        (
            currentOffset,
            targetOffset,
            Time.deltaTime * 2f  
        );

        Vector3 targetPosition = target.TransformPoint(currentOffset);

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );

        Vector3 lookTarget = target.position + Vector3.up * lookHeight;
        Vector3 direction = lookTarget - transform.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                rotationSmoothSpeed * Time.deltaTime
            );
        }
    }
}