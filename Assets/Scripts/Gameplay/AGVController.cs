using UnityEngine;

namespace Argo
{
    /// <summary>Pilotage type voiture RC : haut/bas = marche avant/arriere, gauche/droite = braquage.</summary>
    public class AGVController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 0.35f;
        [SerializeField] private float turnSpeed = 120f;
        [SerializeField] private float operatingRadius = 3f;

        private Vector2 input;
        private Vector3 homePosition;

        public float CurrentSpeed { get; private set; }
        public float DistanceTravelled { get; private set; }

        public void SetHome(Vector3 position)
        {
            homePosition = position;
            DistanceTravelled = 0f;
        }

        public void SetInput(Vector2 value) => input = value;

        private void Update()
        {
            var mission = MissionManager.Instance;
            if (mission == null || mission.State != MissionState.Running) { CurrentSpeed = 0f; return; }

            float throttle = input.y;
            float steer = input.x;

            // Braquage inverse en marche arriere, comme une voiture ;
            // pivot sur place autorise (plus lent) pour ne jamais rester coince.
            float steerSign = throttle < -0.01f ? -1f : 1f;
            float pivotFactor = Mathf.Abs(throttle) > 0.01f ? 1f : 0.6f;
            transform.Rotate(0f, steer * steerSign * turnSpeed * pivotFactor * Time.deltaTime, 0f);

            Vector3 target = transform.position + transform.forward * (throttle * moveSpeed * Time.deltaTime);

            // Zone d'operation : l'AGV reste dans un rayon autour de son point de depose.
            Vector3 flat = target - homePosition; flat.y = 0f;
            if (flat.magnitude > operatingRadius)
                target = homePosition + flat.normalized * operatingRadius;
            target.y = homePosition.y;

            float moved = (target - transform.position).magnitude;
            transform.position = target;

            CurrentSpeed = Time.deltaTime > 0f ? moved / Time.deltaTime : 0f;
            DistanceTravelled += moved;
            if (moved > 0.0001f || Mathf.Abs(steer) > 0.01f) mission.NotifyAgvMoved();
        }
    }
}
