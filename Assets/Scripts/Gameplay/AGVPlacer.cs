using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace Argo
{
    /// <summary>Place l'AGV sur le sol detecte d'un tap, puis lance la mission.</summary>
    public class AGVPlacer : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private ARPlaneManager planeManager;
        [SerializeField] private GameObject agvPrefab;
        [SerializeField] private CollectibleSpawner spawner;

        private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();
        private GameObject agvInstance;

        public AGVController Agv { get; private set; }
        public int PlaneCount => planeManager != null ? planeManager.trackables.count : 0;

        private void Update()
        {
            var mission = MissionManager.Instance;
            if (mission == null) return;

            if (mission.State == MissionState.Scanning && PlaneCount > 0)
                mission.SetState(MissionState.Placement);

            if (mission.State != MissionState.Placement) return;

            if (!TryGetTap(out Vector2 screenPos)) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            if (!raycastManager.Raycast(screenPos, Hits, TrackableType.PlaneWithinPolygon)) return;

            Pose pose = Hits[0].pose;
            PlaceAgv(pose);
            spawner.Spawn(pose.position);
            mission.SetState(MissionState.Running);
        }

        private void PlaceAgv(Pose pose)
        {
            if (agvInstance == null)
            {
                agvInstance = Instantiate(agvPrefab, pose.position, pose.rotation);
                Agv = agvInstance.GetComponent<AGVController>();
            }
            else
            {
                agvInstance.transform.SetPositionAndRotation(pose.position, pose.rotation);
            }
            Agv.SetHome(pose.position);
        }

        private static bool TryGetTap(out Vector2 position)
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                position = Touchscreen.current.primaryTouch.position.ReadValue();
                return true;
            }
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                position = Mouse.current.position.ReadValue();
                return true;
            }
            position = default;
            return false;
        }
    }
}
