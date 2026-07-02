using System.Collections.Generic;
using UnityEngine;

namespace Argo
{
    /// <summary>Repartit les colis (grands et petits) en anneau autour du point de depose de l'AGV.</summary>
    public class CollectibleSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject[] collectiblePrefabs;
        [SerializeField] private float minRadius = 0.5f;
        [SerializeField] private float maxRadius = 1.6f;

        private readonly List<GameObject> spawned = new List<GameObject>();

        public void Spawn(Vector3 center)
        {
            Clear();
            int count = collectiblePrefabs.Length;

            // Melange l'ordre pour ne pas grouper les colis de meme taille.
            var order = new List<int>();
            for (int i = 0; i < count; i++) order.Add(i);
            for (int i = count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }

            for (int i = 0; i < count; i++)
            {
                float angle = (360f / count) * i + Random.Range(-12f, 12f);
                float radius = Random.Range(minRadius, maxRadius);
                Vector3 offset = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * radius;
                var go = Instantiate(collectiblePrefabs[order[i]], center + offset, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
                spawned.Add(go);
            }
        }

        public void Clear()
        {
            foreach (var go in spawned) if (go != null) Destroy(go);
            spawned.Clear();
        }
    }
}
