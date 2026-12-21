using UnityEngine;

namespace NeonFrontier.Gameplay
{
    [RequireComponent(typeof(Collider))]
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private int points = 100;
        private bool awarded;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (awarded || !other.GetComponentInParent<NeonFrontier.Vehicle.VehicleController>()) return;
            awarded = true;
            ScoreManager.Add(points);
        }

        public void ResetCheckpoint() => awarded = false;
    }
}
