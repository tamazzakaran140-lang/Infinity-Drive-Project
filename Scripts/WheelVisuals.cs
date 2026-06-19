using UnityEngine;

public class WheelVisuals : MonoBehaviour
{
    [Header("References")]
    public Rigidbody carRb;
    public Transform frontLeftWheel;
    public Transform frontRightWheel;
    public Transform rearLeftWheel;
    public Transform rearRightWheel;

    [Header("Settings")]
    public float wheelRadius = 0.35f;
    public float maxSteerAngle = 30f;

    private float currentSteerAngle;
    private float wheelRotation;

    void Update()
    {
        if (carRb == null) return;

        float steerInput = Input.GetAxis("Horizontal");
        currentSteerAngle = steerInput * maxSteerAngle;

        float speed = Vector3.Dot(carRb.linearVelocity, carRb.transform.forward);
        float rotationAmount = (speed / (2f * Mathf.PI * wheelRadius)) * 360f * Time.deltaTime;

        wheelRotation += rotationAmount;

        UpdateWheel(frontLeftWheel, true);
        UpdateWheel(frontRightWheel, true);
        UpdateWheel(rearLeftWheel, false);
        UpdateWheel(rearRightWheel, false);
    }

    void UpdateWheel(Transform wheel, bool isFrontWheel)
    {
        if (wheel == null) return;

        if (isFrontWheel)
        {
            wheel.localRotation = Quaternion.Euler(wheelRotation, currentSteerAngle, 0f);
        }
        else
        {
            wheel.localRotation = Quaternion.Euler(wheelRotation, 0f, 0f);
        }
    }
}