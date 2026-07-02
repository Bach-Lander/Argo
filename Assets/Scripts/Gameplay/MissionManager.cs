using System;
using UnityEngine;

namespace Argo
{
    public enum MissionState { Scanning, Placement, Running, Complete }

    /// <summary>Pilote le cycle de mission : scan du sol, placement de l'AGV, mission, rapport.</summary>
    public class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }

        [SerializeField] private int collectibleTotal = 8;

        public MissionState State { get; private set; } = MissionState.Scanning;
        public int Collected { get; private set; }
        public int Total => collectibleTotal;
        public float ElapsedTime { get; private set; }
        public bool TimerRunning { get; private set; }

        public event Action<MissionState> StateChanged;
        public event Action<int, int> CollectedChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Update()
        {
            if (TimerRunning) ElapsedTime += Time.deltaTime;
        }

        public void SetState(MissionState state)
        {
            if (State == state) return;
            State = state;
            StateChanged?.Invoke(state);
        }

        /// <summary>Le chrono ne demarre qu'au premier deplacement de l'AGV.</summary>
        public void NotifyAgvMoved()
        {
            if (State == MissionState.Running && !TimerRunning) TimerRunning = true;
        }

        public void RegisterCollect()
        {
            Collected = Mathf.Min(Collected + 1, collectibleTotal);
            CollectedChanged?.Invoke(Collected, collectibleTotal);
            if (Collected >= collectibleTotal)
            {
                TimerRunning = false;
                SetState(MissionState.Complete);
            }
        }

        public void ResetMission()
        {
            Collected = 0;
            ElapsedTime = 0f;
            TimerRunning = false;
            CollectedChanged?.Invoke(0, collectibleTotal);
            SetState(MissionState.Placement);
        }
    }
}
