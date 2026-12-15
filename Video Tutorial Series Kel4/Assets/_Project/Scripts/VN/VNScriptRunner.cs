using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HouseOfSecret
{
    /// <summary>
    /// Ren'Py-style VN Script Runner: interprets parsed .vn scripts command-by-command,
    /// handling scene/show/hide, dialogue, branching menus, conditions, jumps, and gameplay hooks.
    /// </summary>
    public class VNScriptRunner : MonoBehaviour
    {
        [Header("Core VN References")]
        [SerializeField] private VNStageController stageController;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private ChoiceHandler choiceHandler;

        [Header("VN Script Files (.vn)")]
        [SerializeField] private List<TextAsset> scriptFiles = new List<TextAsset>();
        [SerializeField] private string entryLabel = "prologue_start";
        [SerializeField] private bool autoStartOnPlay = true;

        public event Action OnInvestigationRequested;
        public event Action OnDeductionRequested;
        public event Action<bool, string> OnAudioRequested; // (isBgm, clipID)
        public event Action<float, float> OnCameraShakeRequested; // (intensity, duration)
        public event Action<string> OnTitleCardRequested;
        public event Action OnReturnToMenuRequested;
        public event Action OnScriptCompleted;

        private VNScript _loadedScript;
        private Coroutine _runCoroutine;
        private string _pendingJumpLabel;

        public bool IsRunning => _runCoroutine != null;

        public void ConfigureReferences(
            VNStageController stage,
            DialogueManager dialogue,
            ChoiceHandler choice,
            List<TextAsset> scripts = null,
            string startLabel = null)
        {
            stageController = stage;
            dialogueManager = dialogue;
            choiceHandler = choice;
            if (scripts != null) scriptFiles = scripts;
            if (!string.IsNullOrEmpty(startLabel)) entryLabel = startLabel;
        }

        private void Start()
        {
            if (autoStartOnPlay && scriptFiles.Count > 0)
            {
                LoadConfiguredScripts();
                StartAtLabel(entryLabel);
            }
        }

        public bool LoadConfiguredScripts()
        {
            var inputs = new List<(string name, string content)>();
            foreach (var asset in scriptFiles)
            {
                if (asset != null)
                    inputs.Add((asset.name, asset.text));
            }

            var parseResult = RenpyScriptParser.ParseMultiple(inputs);
            if (!parseResult.Success)
            {
                foreach (var err in parseResult.Errors)
                    Debug.LogError($"[VNScriptRunner] Parse Error: {err}");
            }

            _loadedScript = parseResult.Script;
            return parseResult.Success;
        }

        public bool LoadRawScript(string rawVnText, string sourceName = "runtime.vn")
        {
            var parseResult = RenpyScriptParser.Parse(rawVnText, sourceName);
            if (!parseResult.Success)
            {
                foreach (var err in parseResult.Errors)
                    Debug.LogError($"[VNScriptRunner] Parse Error: {err}");
            }

            _loadedScript = parseResult.Script;
            return parseResult.Success;
        }

        public void StartAtLabel(string labelName)
        {
            if (_loadedScript == null)
            {
                Debug.LogError("[VNScriptRunner] No VN script loaded.");
                return;
            }

            if (_runCoroutine != null)
                StopCoroutine(_runCoroutine);

            int startIndex = 0;
            if (!string.IsNullOrEmpty(labelName))
            {
                if (!_loadedScript.Labels.TryGetValue(labelName, out startIndex))
                {
                    Debug.LogError($"[VNScriptRunner] Label '{labelName}' not found.");
                    return;
                }
            }

            _pendingJumpLabel = null;
            _runCoroutine = StartCoroutine(RunFromIndex(startIndex));
        }

        public void StopScript()
        {
            if (_runCoroutine != null)
            {
                StopCoroutine(_runCoroutine);
                _runCoroutine = null;
            }
        }

        private IEnumerator RunFromIndex(int startIndex)
        {
            int ip = startIndex;
            while (ip < _loadedScript.Commands.Count)
            {
                VNCommand cmd = _loadedScript.Commands[ip];
                yield return ExecuteCommand(cmd);

                if (!string.IsNullOrEmpty(_pendingJumpLabel))
                {
                    string target = _pendingJumpLabel;
                    _pendingJumpLabel = null;
                    if (_loadedScript.Labels.TryGetValue(target, out int targetIdx))
                    {
                        ip = targetIdx;
                        continue;
                    }
                    else
                    {
                        Debug.LogError($"[VNScriptRunner] Jump label '{target}' not found.");
                        break;
                    }
                }

                ip++;
            }

            _runCoroutine = null;
            OnScriptCompleted?.Invoke();
        }

        private IEnumerator ExecuteCommandList(List<VNCommand> commands)
        {
            foreach (var cmd in commands)
            {
                yield return ExecuteCommand(cmd);
                if (!string.IsNullOrEmpty(_pendingJumpLabel))
                    yield break;
            }
        }

        private IEnumerator ExecuteCommand(VNCommand cmd)
        {
            var state = GameStateManager.EnsureInstance();

            switch (cmd)
            {
                case LabelCommand:
                    yield break;

                case SceneCommand scene:
                    if (stageController != null)
                        yield return stageController.ExecuteScene(scene.BgID, scene.Transition);
                    break;

                case ShowCharacterCommand show:
                    if (stageController != null)
                        yield return stageController.ExecuteShow(show);
                    break;

                case HideCharacterCommand hide:
                    if (stageController != null)
                        yield return stageController.ExecuteHide(hide.CharacterID, hide.Transition);
                    break;

                case SayCommand say:
                    if (dialogueManager != null)
                    {
                        string displayName = string.Empty;
                        Color nameColor = new Color(0.918f, 0.886f, 0.827f, 1f);

                        if (!string.IsNullOrEmpty(say.SpeakerID) &&
                            !string.Equals(say.SpeakerID, "narrator", StringComparison.OrdinalIgnoreCase))
                        {
                            var def = stageController != null && stageController.CharacterDatabase != null
                                ? stageController.CharacterDatabase.GetCharacter(say.SpeakerID)
                                : null;

                            displayName = def != null ? def.displayName : say.SpeakerID;
                            if (def != null) nameColor = def.nameColor;
                        }

                        yield return dialogueManager.ShowLine(displayName, nameColor, say.Text, say.IsContradiction);
                    }
                    break;

                case MenuCommand menu:
                    if (choiceHandler != null)
                    {
                        VNMenuOption selected = null;
                        choiceHandler.ShowChoices(menu.Options, opt => selected = opt);
                        while (selected == null)
                            yield return null;

                        yield return ExecuteCommandList(selected.Body);
                    }
                    break;

                case JumpCommand jump:
                    _pendingJumpLabel = jump.TargetLabel;
                    break;

                case IfCommand ifCmd:
                    bool condResult = EvaluateCondition(ifCmd, state);
                    yield return ExecuteCommandList(condResult ? ifCmd.ThenBranch : ifCmd.ElseBranch);
                    break;

                case ModifyComposureCommand comp:
                    int actualDelta = state.ModifyComposure(comp.Delta, comp.IsEmpathy);
                    if (actualDelta <= -25 && stageController != null)
                        stageController.TriggerCharacterShake();
                    break;

                case UnlockClueCommand unlock:
                    state.AddClue(unlock.ClueID);
                    OnAudioRequested?.Invoke(false, "SFX_ClueUnlock");
                    break;

                case CheckSlipCommand slip:
                    if (state.CheckAndUnlockSlip())
                    {
                        OnAudioRequested?.Invoke(false, "SFX_ClueUnlock");
                        if (!string.IsNullOrEmpty(slip.JumpLabelIfUnlocked))
                            _pendingJumpLabel = slip.JumpLabelIfUnlocked;
                    }
                    break;

                case PlayAudioCommand audio:
                    OnAudioRequested?.Invoke(audio.IsBgm, audio.ClipID);
                    break;

                case CameraShakeCommand shake:
                    OnCameraShakeRequested?.Invoke(shake.Intensity, shake.Duration);
                    break;

                case GameplayEventCommand evt:
                    yield return HandleGameplayEvent(evt, state);
                    break;
            }
        }

        private IEnumerator HandleGameplayEvent(GameplayEventCommand evt, GameStateManager state)
        {
            switch (evt.EventName)
            {
                case "end_turn":
                    int remaining = state.ConsumeTurn();
                    if (remaining <= 0)
                    {
                        if (dialogueManager != null) dialogueManager.SetVisible(false);
                        OnDeductionRequested?.Invoke();
                        StopScript();
                    }
                    break;

                case "start_investigation":
                    if (dialogueManager != null) dialogueManager.SetVisible(false);
                    OnInvestigationRequested?.Invoke();
                    StopScript();
                    break;

                case "open_deduction":
                    if (dialogueManager != null) dialogueManager.SetVisible(false);
                    OnDeductionRequested?.Invoke();
                    StopScript();
                    break;

                case "show_title_card":
                    if (dialogueManager != null) dialogueManager.SetVisible(false);
                    OnTitleCardRequested?.Invoke(evt.Argument);
                    yield return new WaitForSeconds(2.0f);
                    break;

                case "return_to_menu":
                    OnReturnToMenuRequested?.Invoke();
                    StopScript();
                    break;
            }
        }

        private static bool EvaluateCondition(IfCommand ifCmd, GameStateManager state)
        {
            switch (ifCmd.ConditionKind)
            {
                case VNConditionKind.RouteEquals:
                    return state.SelectedRoute == ifCmd.RouteArg;
                case VNConditionKind.ComposureAtMost:
                    return state.ComposureScore <= ifCmd.IntArg;
                case VNConditionKind.ComposureGreaterThan:
                    return state.ComposureScore > ifCmd.IntArg;
                case VNConditionKind.HasClue:
                    return state.HasClue(ifCmd.StringArg);
                case VNConditionKind.SlipUnlocked:
                    return state.IsSlipUnlocked;
                default:
                    return false;
            }
        }
    }
}
