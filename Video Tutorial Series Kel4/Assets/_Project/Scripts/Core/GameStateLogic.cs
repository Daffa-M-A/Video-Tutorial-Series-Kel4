using System;
using System.Collections.Generic;

namespace HouseOfSecret
{
    /// <summary>
    /// Pure C# core game state and rule evaluator for House Of Secret.
    /// Kept independent of MonoBehaviour so it can be unit-tested cleanly.
    /// </summary>
    [Serializable]
    public class GameStateLogic
    {
        public const int MaxComposure = 100;
        public const int MinComposure = 0;
        public const int CriticalComposureThreshold = 30;
        public const int SlipComposureThreshold = 50;
        public const int MaxTurns = 6;
        public const int JohanCharmBonus = -5;

        public const string ClueMirrorAngle = "Clue_MirrorAngle";
        public const string ClueLedgerPage = "Clue_LedgerPage";
        public const string ClueBalconyKey = "Clue_BalconyKey";

        public PlayerRoute SelectedRoute { get; private set; } = PlayerRoute.None;
        public int ComposureScore { get; private set; } = MaxComposure;
        public int RemainingTurns { get; private set; } = MaxTurns;
        public bool IsMirrorMode { get; private set; } = false;
        public bool IsSlipUnlocked { get; private set; } = false;
        public string SubmittedClueID { get; private set; } = string.Empty;

        private readonly List<string> _collectedClues = new List<string>();
        public IReadOnlyList<string> CollectedClues => _collectedClues;

        /// <summary>
        /// Current 1-based interrogation turn (1..6). Returns 6 once all turns are spent.
        /// </summary>
        public int CurrentTurnNumber => Math.Min(MaxTurns, (MaxTurns - RemainingTurns) + 1);

        public bool IsComposureCritical => ComposureScore <= CriticalComposureThreshold;

        public void ResetAll(PlayerRoute route = PlayerRoute.None)
        {
            SelectedRoute = route;
            ComposureScore = MaxComposure;
            RemainingTurns = MaxTurns;
            IsMirrorMode = false;
            IsSlipUnlocked = false;
            SubmittedClueID = string.Empty;
            _collectedClues.Clear();
        }

        public void SetRoute(PlayerRoute route)
        {
            SelectedRoute = route;
        }

        /// <summary>
        /// Applies a composure delta with Johan's Charm bonus (-5 on Empathy choices)
        /// and clamps between 0 and 100. Returns the actual effective delta applied.
        /// </summary>
        public int ModifyComposure(int baseDelta, bool isEmpathy = false)
        {
            int effectiveDelta = baseDelta;
            if (isEmpathy && SelectedRoute == PlayerRoute.Johan)
            {
                effectiveDelta += JohanCharmBonus;
            }

            int previous = ComposureScore;
            ComposureScore = Clamp(ComposureScore + effectiveDelta, MinComposure, MaxComposure);
            return ComposureScore - previous;
        }

        /// <summary>
        /// Consumes one interrogation turn. Returns remaining turns (clamped at 0).
        /// </summary>
        public int ConsumeTurn()
        {
            RemainingTurns = Math.Max(0, RemainingTurns - 1);
            return RemainingTurns;
        }

        public bool AddClue(string clueID)
        {
            if (string.IsNullOrWhiteSpace(clueID))
                return false;

            string trimmed = clueID.Trim();
            if (_collectedClues.Contains(trimmed))
                return false;

            _collectedClues.Add(trimmed);
            return true;
        }

        public bool HasClue(string clueID)
        {
            if (string.IsNullOrWhiteSpace(clueID))
                return true;

            return _collectedClues.Contains(clueID.Trim());
        }

        public void SetMirrorMode(bool active)
        {
            IsMirrorMode = active;
        }

        public bool ToggleMirrorMode()
        {
            IsMirrorMode = !IsMirrorMode;
            return IsMirrorMode;
        }

        /// <summary>
        /// Checkpoint Mekanik: if composureScore <= 50 on Turn 4 or Turn 5,
        /// unlocks Voss's accidental slip and awards Clue_BalconyKey.
        /// </summary>
        public bool CheckAndUnlockSlip()
        {
            if (IsSlipUnlocked)
                return false;

            int turn = CurrentTurnNumber;
            if ((turn == 4 || turn == 5) && ComposureScore <= SlipComposureThreshold)
            {
                IsSlipUnlocked = true;
                AddClue(ClueBalconyKey);
                return true;
            }

            return false;
        }

        public void SubmitClue(string clueID)
        {
            SubmittedClueID = clueID?.Trim() ?? string.Empty;
        }

        /// <summary>
        /// True Ending: composureScore <= 30 AND submittedClueID is Clue_BalconyKey
        /// (or Clue_MirrorAngle if Clue_BalconyKey was not unlocked).
        /// Otherwise: Bad Ending.
        /// </summary>
        public EndingType EvaluateEnding()
        {
            if (ComposureScore > CriticalComposureThreshold)
                return EndingType.BadEnding;

            if (string.Equals(SubmittedClueID, ClueBalconyKey, StringComparison.Ordinal))
                return EndingType.TrueEnding;

            if (!HasClue(ClueBalconyKey) &&
                string.Equals(SubmittedClueID, ClueMirrorAngle, StringComparison.Ordinal))
                return EndingType.TrueEnding;

            return EndingType.BadEnding;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
