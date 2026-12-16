
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    [Header("Wheels")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Driving")]
    public float motorTorque = 1500f;
    public float brakeForce = 3000f;
    public float steeringAngle = 30f;
    public float maxSpeed = 160f;

    [Header("Camera")]
    public Transform driverCamera;

    private Rigidbody rb;

    private float throttle;
    private float steering;
    private float brake;

    public bool IsDriving { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1400f;
        rb.centerOfMass =
            new Vector3(0f, -0.5f, 0f);
    }

    private void FixedUpdate()
    {
        if (!IsDriving)
            return;

        HandleSteering();
        HandleMotor();
        HandleBrakes();
    }

    public void SetThrottle(float value)
    {
        throttle = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetSteering(float value)
    {
        steering = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetBrake(float value)
    {
        brake = Mathf.Clamp01(value);
    }

    public void StartDriving(Transform cameraTarget)
    {
        IsDriving = true;

        if (cameraTarget != null)
            driverCamera = cameraTarget;
    }

    public void StopDriving()
    {
        IsDriving = false;
        throttle = 0f;
        steering = 0f;
        brake = 1f;

        ApplyBrakes(brakeForce);
    }

    private void HandleSteering()
    {
        float angle = steering * steeringAngle;

        frontLeft.steerAngle = angle;
        frontRight.steerAngle = angle;
    }

    private void HandleMotor()
    {
        float speed = rb.linearVelocity.magnitude * 3.6f;

        float torque = speed < maxSpeed
            ? throttle * motorTorque
            : 0f;

        rearLeft.motorTorque = torque;
        rearRight.motorTorque = torque;
    }

    private void HandleBrakes()
    {
        ApplyBrakes(brake * brakeForce);
    }

    private void ApplyBrakes(float force)
    {
        frontLeft.brakeTorque = force;
        frontRight.brakeTorque = force;
        rearLeft.brakeTorque = force;
        rearRight.brakeTorque = force;
    }
}
