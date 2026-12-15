using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Wires VNScriptRunner presentation & navigation events and runtime HUD buttons inside Ballroom_Main.unity.
    /// </summary>
    public class BallroomSceneOrchestrator : MonoBehaviour
    {
        [SerializeField] private VNScriptRunner scriptRunner;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private CameraShakeEffect cameraShake;
        [SerializeField] private HUDController hudController;
        [SerializeField] private MirrorModeController mirrorController;
        [SerializeField] private CaseBoardUI caseBoardUI;
        [SerializeField] private BacklogManager backlogManager;

        [Header("Runtime Utility Buttons")]
        [SerializeField] private Button mirrorToggleButton;
        [SerializeField] private Button caseBoardButton;
        [SerializeField] private Button backlogButton;

        [SerializeField] private string characterSelectSceneName = "CharacterSelect";

        public void ConfigureReferences(
            VNScriptRunner runner,
            AudioManager audio,
            CameraShakeEffect shake,
            HUDController hud,
            MirrorModeController mirror = null,
            CaseBoardUI caseBoard = null,
            BacklogManager backlog = null,
            Button mirrorBtn = null,
            Button caseBtn = null,
            Button backlogBtn = null)
        {
            scriptRunner = runner;
            audioManager = audio;
            cameraShake = shake;
            hudController = hud;
            mirrorController = mirror;
            caseBoardUI = caseBoard;
            backlogManager = backlog;
            mirrorToggleButton = mirrorBtn;
            caseBoardButton = caseBtn;
            backlogButton = backlogBtn;
        }

        private void Start()
        {
            if (mirrorToggleButton != null && mirrorController != null)
            {
                mirrorToggleButton.onClick.RemoveListener(mirrorController.ToggleMirrorMode);
                mirrorToggleButton.onClick.AddListener(mirrorController.ToggleMirrorMode);
            }

            if (caseBoardButton != null && caseBoardUI != null)
            {
                caseBoardButton.onClick.RemoveListener(caseBoardUI.TogglePanel);
                caseBoardButton.onClick.AddListener(caseBoardUI.TogglePanel);
            }

            if (backlogButton != null && backlogManager != null)
            {
                backlogButton.onClick.RemoveListener(backlogManager.TogglePanel);
                backlogButton.onClick.AddListener(backlogManager.TogglePanel);
            }
        }

        private void OnEnable()
        {
            if (scriptRunner == null) return;
            scriptRunner.OnAudioRequested += HandleAudio;
            scriptRunner.OnCameraShakeRequested += HandleShake;
            scriptRunner.OnTitleCardRequested += HandleTitleCard;
            scriptRunner.OnReturnToMenuRequested += HandleReturnToMenu;
        }

        private void OnDisable()
        {
            if (scriptRunner == null) return;
            scriptRunner.OnAudioRequested -= HandleAudio;
            scriptRunner.OnCameraShakeRequested -= HandleShake;
            scriptRunner.OnTitleCardRequested -= HandleTitleCard;
            scriptRunner.OnReturnToMenuRequested -= HandleReturnToMenu;
        }

        private void HandleAudio(bool isBgm, string clipID)
        {
            if (audioManager != null)
                audioManager.HandleAudioRequest(isBgm, clipID);
        }

        private void HandleShake(float intensity, float duration)
        {
            if (cameraShake != null)
                cameraShake.TriggerShake(intensity, duration);
        }

        private void HandleTitleCard(string title)
        {
            if (hudController != null)
                hudController.ShowTitleCard(title);
        }

        private void HandleReturnToMenu()
        {
            SceneTransitioner.EnsureInstance().LoadScene(characterSelectSceneName);
        }
    }
}
