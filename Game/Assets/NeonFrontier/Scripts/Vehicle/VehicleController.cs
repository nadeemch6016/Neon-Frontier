using UnityEngine;

namespace NeonFrontier.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private MonoBehaviour inputSource;
        [Header("Wheel Colliders")]
        [SerializeField] private WheelCollider frontLeft;
        [SerializeField] private WheelCollider frontRight;
        [SerializeField] private WheelCollider rearLeft;
        [SerializeField] private WheelCollider rearRight;
        [Header("Wheel Visuals")]
        [SerializeField] private Transform frontLeftVisual;
        [SerializeField] private Transform frontRightVisual;
        [SerializeField] private Transform rearLeftVisual;
        [SerializeField] private Transform rearRightVisual;
        [Header("Tuning - prototype values")]
        [SerializeField] private float motorTorque = 1400f;
        [SerializeField] private float brakeTorque = 2600f;
        [SerializeField] private float handbrakeTorque = 4500f;
        [SerializeField] private float maxSteerAngle = 30f;
        [SerializeField] private float steeringAtSpeedFactor = 0.55f;
        [SerializeField] private float downforce = 35f;
        [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.45f, 0f);

        private Rigidbody body;
        private IVehicleInput vehicleInput;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass += centerOfMassOffset;
            vehicleInput = inputSource as IVehicleInput;
            if (vehicleInput == null)
                Debug.LogError("VehicleController: Input Source must implement IVehicleInput.", this);
            if (!WheelsAssigned())
                Debug.LogError("VehicleController: Assign all four WheelColliders.", this);
        }

        private void FixedUpdate()
        {
            if (vehicleInput == null || !WheelsAssigned()) return;

            float speedKph = body.velocity.magnitude * 3.6f;
            float steerLimit = Mathf.Lerp(maxSteerAngle,
                maxSteerAngle * steeringAtSpeedFactor, Mathf.InverseLerp(0f, 120f, speedKph));

            frontLeft.steerAngle = vehicleInput.Steering * steerLimit;
            frontRight.steerAngle = vehicleInput.Steering * steerLimit;

            float torque = vehicleInput.Throttle * motorTorque;
            rearLeft.motorTorque = torque;
            rearRight.motorTorque = torque;

            float serviceBrake = vehicleInput.Brake * brakeTorque;
            float parkBrake = vehicleInput.Handbrake ? handbrakeTorque : 0f;
            frontLeft.brakeTorque = serviceBrake;
            frontRight.brakeTorque = serviceBrake;
            rearLeft.brakeTorque = Mathf.Max(serviceBrake, parkBrake);
            rearRight.brakeTorque = Mathf.Max(serviceBrake, parkBrake);

            body.AddForce(-transform.up * downforce * body.velocity.magnitude, ForceMode.Force);
            UpdateWheel(frontLeft, frontLeftVisual);
            UpdateWheel(frontRight, frontRightVisual);
            UpdateWheel(rearLeft, rearLeftVisual);
            UpdateWheel(rearRight, rearRightVisual);
        }

        private bool WheelsAssigned() =>
            frontLeft != null && frontRight != null && rearLeft != null && rearRight != null;

        private static void UpdateWheel(WheelCollider wheel, Transform visual)
        {
            if (visual == null) return;
            wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
            visual.SetPositionAndRotation(position, rotation);
        }

        public void ResetVehicle()
        {
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            transform.position += Vector3.up * 1.5f;
            transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        }
    }
}
