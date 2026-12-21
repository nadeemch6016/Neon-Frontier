using UnityEngine;

namespace NeonFrontier.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private MonoBehaviour inputSource;
        [Header("Wheel Colliders")]
        [SerializeField] private WheelCollider frontLeft, frontRight, rearLeft, rearRight;
        [Header("Wheel Visuals")]
        [SerializeField] private Transform frontLeftVisual, frontRightVisual, rearLeftVisual, rearRightVisual;
        [Header("Prototype tuning")]
        [SerializeField] private float motorTorque = 1800f;
        [SerializeField] private float brakeTorque = 3200f;
        [SerializeField] private float handbrakeTorque = 5000f;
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
        }

        // Runtime scene builder and Inspector workflows both use this setup method.
        public void Configure(MonoBehaviour input, WheelCollider fl, WheelCollider fr,
            WheelCollider rl, WheelCollider rr, Transform flVisual, Transform frVisual,
            Transform rlVisual, Transform rrVisual)
        {
            inputSource = input;
            vehicleInput = input as IVehicleInput;
            frontLeft = fl; frontRight = fr; rearLeft = rl; rearRight = rr;
            frontLeftVisual = flVisual; frontRightVisual = frVisual;
            rearLeftVisual = rlVisual; rearRightVisual = rrVisual;
        }

        private void FixedUpdate()
        {
            if (vehicleInput == null || !WheelsAssigned()) return;

            float speedKph = body.velocity.magnitude * 3.6f;
            float steerLimit = Mathf.Lerp(maxSteerAngle,
                maxSteerAngle * steeringAtSpeedFactor, Mathf.InverseLerp(0f, 120f, speedKph));
            frontLeft.steerAngle = vehicleInput.Steering * steerLimit;
            frontRight.steerAngle = vehicleInput.Steering * steerLimit;

            // Negative throttle is reverse. Input implementations prevent instant direction changes.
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
        }

        private void LateUpdate()
        {
            if (!WheelsAssigned()) return;
            UpdateWheel(frontLeft, frontLeftVisual);
            UpdateWheel(frontRight, frontRightVisual);
            UpdateWheel(rearLeft, rearLeftVisual);
            UpdateWheel(rearRight, rearRightVisual);
        }

        private bool WheelsAssigned() => frontLeft && frontRight && rearLeft && rearRight;

        private static void UpdateWheel(WheelCollider wheel, Transform visual)
        {
            if (!visual) return;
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