using UnityEngine;

namespace NeonFrontier.Vehicle
{
    [CreateAssetMenu(fileName = "VehicleTuningProfile", menuName = "Neon Frontier/Vehicle Tuning Profile")]
    public class VehicleTuningProfile : ScriptableObject
    {
        public VehicleDriveMode driveMode = VehicleDriveMode.RearWheelDrive;
        [Min(100f)] public float motorTorque = 1800f;
        [Min(100f)] public float brakeTorque = 3200f;
        [Min(100f)] public float handbrakeTorque = 5000f;
        [Range(10f, 45f)] public float maxSteerAngle = 30f;
        [Range(0.25f, 1f)] public float steeringAtSpeedFactor = 0.55f;
        [Min(0f)] public float downforce = 35f;
        public Vector3 centerOfMassOffset = new Vector3(0f, -0.45f, 0f);
    }
}