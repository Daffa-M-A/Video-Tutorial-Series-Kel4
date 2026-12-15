using System;
using System.Collections.Generic;
using UnityEngine;

namespace HouseOfSecret
{
    /// <summary>
    /// Persistent Unity Singleton wrapping GameStateLogic and broadcasting state-change events.
    /// </summary>
    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance { get; private set; }

        [Header("Debug / Inspector State")]
        [SerializeField] private PlayerRoute debugDefaultRoute = PlayerRoute.Johan;

        private readonly GameStateLogic _logic = new GameStateLogic();

        public PlayerRoute SelectedRoute => _logic.SelectedRoute;
        public int ComposureScore => _logic.ComposureScore;
        public int RemainingTurns => _logic.RemainingTurns;
        public int CurrentTurnNumber => _logic.CurrentTurnNumber;
        public bool IsComposureCritical => _logic.IsComposureCritical;
        public bool IsMirrorMode => _logic.IsMirrorMode;
        public bool IsSlipUnlocked => _logic.IsSlipUnlocked;
        public string SubmittedClueID => _logic.SubmittedClueID;
        public IReadOnlyList<string> CollectedClues => _logic.CollectedClues;

        public event Action<PlayerRoute> OnRouteChanged;
        public event Action<int, int> OnComposureChanged; // (newScore, effectiveDelta)
        public event Action<int> OnTurnsChanged;          // (remainingTurns)
        public event Action<string> OnClueAdded;          // (clueID)
        public event Action<bool> OnMirrorModeChanged;    // (isMirrorMode)
        public event Action OnSlipUnlocked;
        public event Action<EndingType> OnEndingEvaluated;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (_logic.SelectedRoute == PlayerRoute.None && debugDefaultRoute != PlayerRoute.None)
            {
                _logic.SetRoute(debugDefaultRoute);
            }
        }

        public static GameStateManager EnsureInstance()
        {
            if (Instance != null) return Instance;

            var go = new GameObject("GameStateManager");
            return go.AddComponent<GameStateManager>();
        }

        public void ResetGame(PlayerRoute route = PlayerRoute.None)
        {
            _logic.ResetAll(route);
            OnRouteChanged?.Invoke(_logic.SelectedRoute);
            OnComposureChanged?.Invoke(_logic.ComposureScore, 0);
            OnTurnsChanged?.Invoke(_logic.RemainingTurns);
            OnMirrorModeChanged?.Invoke(_logic.IsMirrorMode);
        }

        public void SelectRoute(PlayerRoute route)
        {
            _logic.SetRoute(route);
            OnRouteChanged?.Invoke(route);
        }

        public int ModifyComposure(int baseDelta, bool isEmpathy = false)
        {
            int actualDelta = _logic.ModifyComposure(baseDelta, isEmpathy);
            OnComposureChanged?.Invoke(_logic.ComposureScore, actualDelta);
            return actualDelta;
        }

        public int ConsumeTurn()
        {
            int remaining = _logic.ConsumeTurn();
            OnTurnsChanged?.Invoke(remaining);
            return remaining;
        }

        public bool AddClue(string clueID)
        {
            if (!_logic.AddClue(clueID))
                return false;

            OnClueAdded?.Invoke(clueID);
            return true;
        }

        public bool HasClue(string clueID) => _logic.HasClue(clueID);

        public void SetMirrorMode(bool active)
        {
            if (_logic.IsMirrorMode == active) return;
            _logic.SetMirrorMode(active);
            OnMirrorModeChanged?.Invoke(_logic.IsMirrorMode);
        }

        public bool ToggleMirrorMode()
        {
            bool state = _logic.ToggleMirrorMode();
            OnMirrorModeChanged?.Invoke(state);
            return state;
        }

        public bool CheckAndUnlockSlip()
        {
            if (!_logic.CheckAndUnlockSlip())
                return false;

            OnClueAdded?.Invoke(GameStateLogic.ClueBalconyKey);
            OnSlipUnlocked?.Invoke();
            return true;
        }

        public EndingType SubmitEvidenceAndEvaluate(string clueID)
        {
            _logic.SubmitClue(clueID);
            EndingType result = _logic.EvaluateEnding();
            OnEndingEvaluated?.Invoke(result);
            return result;
        }
    }
}
