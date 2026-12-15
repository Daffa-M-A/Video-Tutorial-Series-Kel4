using System;
using System.Collections.Generic;

namespace HouseOfSecret
{
    public class VNScript
    {
        public string SourceName { get; set; } = string.Empty;
        public List<VNCommand> Commands { get; } = new List<VNCommand>();
        public Dictionary<string, int> Labels { get; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    }

    public abstract class VNCommand
    {
        public int LineNumber { get; set; }
    }

    public class LabelCommand : VNCommand
    {
        public string LabelName { get; set; }
    }

    public class SceneCommand : VNCommand
    {
        public string BgID { get; set; }
        public VNTransitionType Transition { get; set; } = VNTransitionType.None;
    }

    public class ShowCharacterCommand : VNCommand
    {
        public string CharacterID { get; set; }
        public string Expression { get; set; } = "neutral";
        public StagePosition Position { get; set; } = StagePosition.Center;
        public bool HasExplicitPosition { get; set; }
        public VNTransitionType Transition { get; set; } = VNTransitionType.Dissolve;
    }

    public class HideCharacterCommand : VNCommand
    {
        public string CharacterID { get; set; }
        public VNTransitionType Transition { get; set; } = VNTransitionType.Dissolve;
    }

    public class SayCommand : VNCommand
    {
        public string SpeakerID { get; set; } // empty or "narrator" for narration
        public string Text { get; set; }
        public bool IsContradiction { get; set; }
    }

    public class VNMenuOption
    {
        public int LineNumber { get; set; }
        public string Label { get; set; }
        public string RequiredClueID { get; set; }
        public bool IsEmpathy { get; set; }
        public List<VNCommand> Body { get; } = new List<VNCommand>();
    }

    public class MenuCommand : VNCommand
    {
        public List<VNMenuOption> Options { get; } = new List<VNMenuOption>();
    }

    public class JumpCommand : VNCommand
    {
        public string TargetLabel { get; set; }
    }

    public enum VNConditionKind
    {
        RouteEquals,
        ComposureAtMost,
        ComposureGreaterThan,
        HasClue,
        SlipUnlocked
    }

    public class IfCommand : VNCommand
    {
        public VNConditionKind ConditionKind { get; set; }
        public string StringArg { get; set; }
        public int IntArg { get; set; }
        public PlayerRoute RouteArg { get; set; }
        public List<VNCommand> ThenBranch { get; } = new List<VNCommand>();
        public List<VNCommand> ElseBranch { get; } = new List<VNCommand>();
    }

    public class ModifyComposureCommand : VNCommand
    {
        public int Delta { get; set; }
        public bool IsEmpathy { get; set; }
    }

    public class UnlockClueCommand : VNCommand
    {
        public string ClueID { get; set; }
    }

    public class CheckSlipCommand : VNCommand
    {
        public string JumpLabelIfUnlocked { get; set; }
    }

    public class PlayAudioCommand : VNCommand
    {
        public bool IsBgm { get; set; }
        public string ClipID { get; set; }
    }

    public class CameraShakeCommand : VNCommand
    {
        public float Intensity { get; set; } = 12f;
        public float Duration { get; set; } = 0.35f;
    }

    public class GameplayEventCommand : VNCommand
    {
        public string EventName { get; set; } // end_turn, start_investigation, open_deduction, show_title_card, return_to_menu
        public string Argument { get; set; }
    }
}
