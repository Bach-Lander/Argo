using UnityEngine;

namespace Argo
{
    /// <summary>Colis a collecter : flotte, tourne, et se valide au passage de l'AGV (grand T3 ou petit T4).</summary>
    public class Collectible : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 60f;
        [SerializeField] private float bobAmplitude = 0.02f;
        [SerializeField] private float bobFrequency = 1.5f;
        [SerializeField] private GameObject collectVfxPrefab;
        [SerializeField] private string boxType = "T4";

        private Vector3 basePosition;

        private void Start() => basePosition = transform.position;

        private void Update()
        {
            transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
            transform.position = basePosition + Vector3.up * (bobAmplitude * (1f + Mathf.Sin(Time.time * bobFrequency * Mathf.PI)));
        }

        private void OnTriggerEnter(Collider other)
        {
            var agv = other.GetComponentInParent<AGVController>();
            if (agv == null) return;

            // Le chariot se remplit avec une boite du meme type que le colis ramasse.
            var cargo = agv.GetComponent<AGVCargoVisual>();
            if (cargo != null) cargo.ShowBox(boxType);

            if (collectVfxPrefab != null)
                Destroy(Instantiate(collectVfxPrefab, transform.position, Quaternion.identity), 2f);
            if (MissionManager.Instance != null) MissionManager.Instance.RegisterCollect();
            Destroy(gameObject);
        }
    }
}
