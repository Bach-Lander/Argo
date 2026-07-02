using System.Collections.Generic;
using UnityEngine;

namespace Argo
{
    /// <summary>Remplit visuellement le chariot : une CardBox du type collecte s'active par colis.</summary>
    public class AGVCargoVisual : MonoBehaviour
    {
        private readonly List<GameObject> boxes = new List<GameObject>();

        private void Awake()
        {
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name.StartsWith("CardBox")) boxes.Add(t.gameObject);
            HideAll();
        }

        private void Start()
        {
            var mission = MissionManager.Instance;
            if (mission == null) return;
            mission.CollectedChanged -= OnCollected;
            mission.CollectedChanged += OnCollected;
        }

        private void OnDestroy()
        {
            if (MissionManager.Instance != null)
                MissionManager.Instance.CollectedChanged -= OnCollected;
        }

        /// <summary>Active la prochaine boite cachee du type donne (T3 grande, T4 petite).</summary>
        public void ShowBox(string typePrefix)
        {
            GameObject fallback = null;
            foreach (var box in boxes)
            {
                if (box.activeSelf) continue;
                if (box.name.StartsWith("CardBox Light " + typePrefix)) { box.SetActive(true); return; }
                if (fallback == null) fallback = box;
            }
            if (fallback != null) fallback.SetActive(true);
        }

        private void OnCollected(int collected, int total)
        {
            if (collected == 0) HideAll();
        }

        private void HideAll()
        {
            foreach (var box in boxes) box.SetActive(false);
        }
    }
}
