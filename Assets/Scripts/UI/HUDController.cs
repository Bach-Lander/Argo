using UnityEngine;
using TMPro;

namespace Argo
{
    /// <summary>Met a jour le HUD : panneaux par etat, chrono, compteur, telemetrie, D-pad.</summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Panneaux")]
        [SerializeField] private GameObject scanPanel;
        [SerializeField] private GameObject placePanel;
        [SerializeField] private GameObject missionGroup;
        [SerializeField] private GameObject reportPanel;

        [Header("Mission")]
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text counterText;
        [SerializeField] private TMP_Text speedText;
        [SerializeField] private TMP_Text distanceText;

        [Header("Rapport")]
        [SerializeField] private TMP_Text reportTimeText;
        [SerializeField] private TMP_Text reportCountText;
        [SerializeField] private TMP_Text reportDistanceText;
        [SerializeField] private TMP_Text reportRateText;

        [Header("D-pad")]
        [SerializeField] private HoldButton dpadUp;
        [SerializeField] private HoldButton dpadDown;
        [SerializeField] private HoldButton dpadLeft;
        [SerializeField] private HoldButton dpadRight;

        [Header("References")]
        [SerializeField] private AGVPlacer placer;
        [SerializeField] private CollectibleSpawner spawner;

        private MissionState lastState = (MissionState)(-1);

        private void Update()
        {
            var mission = MissionManager.Instance;
            if (mission == null) return;

            if (mission.State != lastState) { lastState = mission.State; ApplyState(mission.State); }

            if (mission.State != MissionState.Running) return;

            timerText.text = Format(mission.ElapsedTime);
            counterText.text = $"{mission.Collected}/{mission.Total}";

            var agv = placer.Agv;
            if (agv == null) return;

            Vector2 input = new Vector2(
                (dpadRight.IsHeld ? 1f : 0f) - (dpadLeft.IsHeld ? 1f : 0f),
                (dpadUp.IsHeld ? 1f : 0f) - (dpadDown.IsHeld ? 1f : 0f));
            agv.SetInput(input);

            speedText.text = $"{agv.CurrentSpeed:0.00} m/s";
            distanceText.text = $"{agv.DistanceTravelled:0.0} m";
        }

        private void ApplyState(MissionState state)
        {
            scanPanel.SetActive(state == MissionState.Scanning);
            placePanel.SetActive(state == MissionState.Placement);
            missionGroup.SetActive(state == MissionState.Running);
            reportPanel.SetActive(state == MissionState.Complete);

            if (state != MissionState.Complete) return;

            var mission = MissionManager.Instance;
            var agv = placer.Agv;
            reportTimeText.text = Format(mission.ElapsedTime);
            reportCountText.text = $"{mission.Collected}/{mission.Total}";
            reportDistanceText.text = agv != null ? $"{agv.DistanceTravelled:0.0} m" : "-";
            float minutes = Mathf.Max(mission.ElapsedTime / 60f, 0.001f);
            reportRateText.text = $"{mission.Collected / minutes:0.0}/min";
        }

        public void OnNewMissionPressed()
        {
            spawner.Clear();
            MissionManager.Instance.ResetMission();
        }

        private static string Format(float seconds)
        {
            int total = Mathf.FloorToInt(seconds);
            return $"{total / 60:00}:{total % 60:00}";
        }
    }
}
