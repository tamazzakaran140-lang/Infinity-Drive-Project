using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Engine")]
    public float motorForce = 8000f;
    public float brakeForce = 12000f;
    public float maxSpeedKmh = 200f;
    public float accelerationSmoothness = 5f;

    [Header("Steering")]
    public float maxSteerAngle = 30f;
    public float steerSmoothness = 5f;
    public float steerAtMaxSpeed = 10f;

    [Header("Grip")]
    public float sidewaysGrip = 0.95f;
    public float downforce = 80f;

    [Header("Stability")]
    public float angularDrag = 5f;
    public float antiFlipForce = 5000f;
    public float collisionDamping = 0.5f;

    private Rigidbody rb;

    private float moveInput;
    private float steerInput;

    private float currentMotorForce;
    private float currentSteer;

    private float maxSpeed;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.mass = 1400f;
        rb.linearDamping = 0.5f;
        rb.angularDamping = angularDrag;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        rb.centerOfMass = new Vector3(0, -0.5f, 0);

        maxSpeed = maxSpeedKmh / 3.6f;
    }

    void Update()
    {
        moveInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        ApplyEngine();
        ApplySteering();
        ApplyGrip();
        ApplyDownforce();
        LimitSpeed();
        AntiFlip();
    }

    void ApplyEngine()
    {
        float speed = Vector3.Dot(rb.linearVelocity, transform.forward);

        float targetForce = 0f;

        if (moveInput > 0)
        {
            targetForce = motorForce;
        }
        else if (moveInput < 0)
        {
            targetForce = -brakeForce;
        }

        currentMotorForce = Mathf.Lerp(currentMotorForce, targetForce, accelerationSmoothness * Time.fixedDeltaTime);

        if (Mathf.Abs(speed) < maxSpeed)
        {
            rb.AddForce(transform.forward * currentMotorForce);
        }
    }

    void ApplySteering()
    {
        float speed = rb.linearVelocity.magnitude;

        if (speed < 0.5f) return;

        float speedFactor = Mathf.Clamp01(speed / (maxSpeed * 0.6f));
        float steerLimit = Mathf.Lerp(maxSteerAngle, steerAtMaxSpeed, speedFactor);

        float steerDirection = Mathf.Sign(Vector3.Dot(rb.linearVelocity, transform.forward));
        float targetSteer = steerInput * steerLimit * steerDirection;

        currentSteer = Mathf.MoveTowards(currentSteer, targetSteer, steerSmoothness * Time.fixedDeltaTime * 100f);

        float turnRate = currentSteer * 80f * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turnRate, 0f));
    }

    void ApplyGrip()
    {
        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);

        localVelocity.x *= sidewaysGrip;

        rb.linearVelocity = transform.TransformDirection(localVelocity);
    }

    void ApplyDownforce()
    {
        rb.AddForce(-transform.up * downforce * rb.linearVelocity.magnitude);
    }

    void LimitSpeed()
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    void AntiFlip()
    {
        if (Vector3.Dot(transform.up, Vector3.up) < 0.5f)
        {
            rb.AddTorque(transform.right * antiFlipForce * Time.fixedDeltaTime);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        rb.linearVelocity *= collisionDamping;
        rb.angularVelocity *= collisionDamping;
    }
}