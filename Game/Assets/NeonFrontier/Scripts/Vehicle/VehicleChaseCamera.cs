using UnityEngine;

namespace NeonFrontier.Vehicle
{
    public class VehicleChaseCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.5f, -8f);
        [SerializeField] private float positionSmoothTime = 0.12f;
        [SerializeField] private float rotationSharpness = 8f;
        private Vector3 velocity;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desiredPosition = target.TransformPoint(offset);
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition,
                ref velocity, positionSmoothTime);
            Quaternion desiredRotation = Quaternion.LookRotation(
                target.position + target.forward * 4f - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
                1f - Mathf.Exp(-rotationSharpness * Time.deltaTime));
        }

        public void SetTarget(Transform newTarget) => target = newTarget;
    }
}
