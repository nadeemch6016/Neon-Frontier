using UnityEngine;

namespace NeonFrontier.Vehicle
{
    public class MobileVehicleInput : MonoBehaviour, IVehicleInput
    {
        private bool throttlePressed, reversePressed, brakePressed;
        private bool leftPressed, rightPressed, handbrakePressed;

        public float Throttle => throttlePressed ? 1f : reversePressed ? -0.55f : 0f;
        public float Brake => brakePressed ? 1f : 0f;
        public float Steering => (rightPressed ? 1f : 0f) - (leftPressed ? 1f : 0f);
        public bool Handbrake => handbrakePressed;

        public void SetThrottle(bool value) => throttlePressed = value;
        public void SetReverse(bool value) => reversePressed = value;
        public void SetBrake(bool value) => brakePressed = value;
        public void SetLeft(bool value) => leftPressed = value;
        public void SetRight(bool value) => rightPressed = value;
        public void SetHandbrake(bool value) => handbrakePressed = value;
    }
}