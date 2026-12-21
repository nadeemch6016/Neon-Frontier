using UnityEngine;

namespace NeonFrontier.Vehicle
{
    // Keyboard input for Editor/desktop prototype testing.
    public class VehicleInput : MonoBehaviour, IVehicleInput
    {
        public float Throttle { get; private set; }
        public float Brake { get; private set; }
        public float Steering { get; private set; }
        public bool Handbrake { get; private set; }

        private void Update()
        {
            float vertical = Input.GetAxisRaw("Vertical");
            float horizontal = Input.GetAxisRaw("Horizontal");

            Throttle = Mathf.Clamp01(vertical);
            Brake = Mathf.Clamp01(-vertical);
            Steering = Mathf.Clamp(horizontal, -1f, 1f);
            Handbrake = Input.GetKey(KeyCode.Space);
        }
    }
}
