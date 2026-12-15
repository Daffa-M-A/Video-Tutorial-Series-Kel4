using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Coordinates Act 2A crime-scene investigation: activates Ballroom hotspots,
    /// manages Mirror Mode, plays short .vn inspection labels, and transitions into Act 2B interrogation.
    /// </summary>
    public class InvestigationManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private VNScriptRunner scriptRunner;
        [SerializeField] private MirrorModeController mirrorController;
        [SerializeField] private GameObject investigationOverlayRoot;
        [SerializeField] private Button proceedToInterrogationButton;
        [SerializeField] private List<InvestigationHotspot> hotspots = new List<InvestigationHotspot>();

        [Header("Transition Label")]
        [SerializeField] private string interrogationStartLabel = "interrogation_intro";

        private bool _isInvestigating;

        public void ConfigureReferences(
            VNScriptRunner runner,
            MirrorModeController mirror,
            GameObject overlayRoot,
            Button proceedBtn,
            List<InvestigationHotspot> sceneHotspots)
        {
            scriptRunner = runner;
            mirrorController = mirror;
            investigationOverlayRoot = overlayRoot;
            proceedToInterrogationButton = proceedBtn;
            hotspots = sceneHotspots ?? new List<InvestigationHotspot>();

            BindEvents();
            if (investigationOverlayRoot != null)
                investigationOverlayRoot.SetActive(false);
        }

        private void Start()
        {
            BindEvents();
        }

        private void BindEvents()
        {
            if (scriptRunner != null)
            {
                scriptRunner.OnInvestigationRequested -= BeginInvestigation;
                scriptRunner.OnInvestigationRequested += BeginInvestigation;
            }

            if (proceedToInterrogationButton != null)
            {
                proceedToInterrogationButton.onClick.RemoveAllListeners();
                proceedToInterrogationButton.onClick.AddListener(ProceedToInterrogation);
            }

            foreach (var h in hotspots)
            {
                if (h == null) continue;
                h.OnHotspotClicked -= HandleHotspotClicked;
                h.OnHotspotClicked += HandleHotspotClicked;
            }
        }

        public void BeginInvestigation()
        {
            _isInvestigating = true;
            if (investigationOverlayRoot != null)
                investigationOverlayRoot.SetActive(true);

            if (mirrorController != null)
                mirrorController.SetToggleEnabled(true);

            RefreshProceedButton();
        }

        private void HandleHotspotClicked(InvestigationHotspot hotspot)
        {
            if (!_isInvestigating || hotspot == null) return;

            var state = GameStateManager.EnsureInstance();
            if (hotspot.RequiresMirrorMode && !state.IsMirrorMode)
                return;

            // Temporarily hide hotspot overlay while VN plays inspection dialogue
            if (investigationOverlayRoot != null)
                investigationOverlayRoot.SetActive(false);
            if (mirrorController != null)
                mirrorController.SetToggleEnabled(false);

            if (!string.IsNullOrEmpty(hotspot.ClueIDToUnlock))
                state.AddClue(hotspot.ClueIDToUnlock);

            if (scriptRunner != null && !string.IsNullOrEmpty(hotspot.InspectLabelName))
            {
                scriptRunner.StartAtLabel(hotspot.InspectLabelName);
            }
            else
            {
                BeginInvestigation();
            }
        }

        public void ProceedToInterrogation()
        {
            _isInvestigating = false;
            if (investigationOverlayRoot != null)
                investigationOverlayRoot.SetActive(false);
            if (mirrorController != null)
                mirrorController.SetToggleEnabled(false);

            if (scriptRunner != null)
                scriptRunner.StartAtLabel(interrogationStartLabel);
        }

        private void RefreshProceedButton()
        {
            if (proceedToInterrogationButton == null) return;
            var state = GameStateManager.EnsureInstance();
            // Allow proceeding once at least 1 clue (or ideally both initial clues) is collected
            bool ready = state.HasClue(GameStateLogic.ClueMirrorAngle) &&
                         state.HasClue(GameStateLogic.ClueLedgerPage);
            proceedToInterrogationButton.gameObject.SetActive(ready);
        }
    }
}
