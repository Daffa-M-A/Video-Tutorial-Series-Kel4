using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Controls the bottom Dialogue Box: speaker name, typewriter animation (0.03s/char),
    /// skip-typewriter behavior, continue indicator, and Backlog logging.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject dialogueBoxRoot;
        [SerializeField] private TMP_Text speakerNameText;
        [SerializeField] private TMP_Text dialogueBodyText;
        [SerializeField] private GameObject continueIndicator;
        [SerializeField] private Button advanceClickArea;

        [Header("Dependencies")]
        [SerializeField] private BacklogManager backlogManager;

        [Header("Settings")]
        [SerializeField] private float secondsPerCharacter = 0.03f;

        private bool _isWaitingForAdvance;
        private bool _advanceRequested;
        private string _currentFullText = string.Empty;

        public void ConfigureReferences(
            GameObject boxRoot,
            TMP_Text speakerText,
            TMP_Text bodyText,
            GameObject indicator,
            Button clickArea,
            BacklogManager backlog)
        {
            dialogueBoxRoot = boxRoot;
            speakerNameText = speakerText;
            dialogueBodyText = bodyText;
            continueIndicator = indicator;
            advanceClickArea = clickArea;
            backlogManager = backlog;
            BindClickArea();
        }

        private void Start()
        {
            BindClickArea();
            var input = GameInputHandler.EnsureInstance();
            input.OnAdvancePressed -= RequestAdvance;
            input.OnAdvancePressed += RequestAdvance;
        }

        private void OnEnable()
        {
            var input = GameInputHandler.EnsureInstance();
            input.OnAdvancePressed -= RequestAdvance;
            input.OnAdvancePressed += RequestAdvance;
        }

        private void OnDisable()
        {
            if (GameInputHandler.Instance != null)
                GameInputHandler.Instance.OnAdvancePressed -= RequestAdvance;
        }

        private void Update()
        {
            if (!_isWaitingForAdvance) return;
            if (dialogueBoxRoot == null || !dialogueBoxRoot.activeInHierarchy) return;
            if (backlogManager != null && backlogManager.IsOpen) return;

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                // Ignore left clicks on other interactive buttons (e.g., Mirror, Case Board, Backlog, Choices)
                if (!IsPointerOverOtherButton())
                    RequestAdvance();
            }
        }

        private bool IsPointerOverOtherButton()
        {
            if (EventSystem.current == null) return false;
            var currentObj = EventSystem.current.currentSelectedGameObject;
            var pointerData = new PointerEventData(EventSystem.current)
            {
                position = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero
            };
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            foreach (var r in results)
            {
                var btn = r.gameObject.GetComponentInParent<Button>();
                if (btn != null && btn != advanceClickArea)
                    return true;
            }
            return false;
        }

        private void BindClickArea()
        {
            if (advanceClickArea != null)
            {
                advanceClickArea.onClick.RemoveListener(RequestAdvance);
                advanceClickArea.onClick.AddListener(RequestAdvance);
            }
        }

        public void SetVisible(bool visible)
        {
            if (dialogueBoxRoot != null)
                dialogueBoxRoot.SetActive(visible);
        }

        public void RequestAdvance()
        {
            if (backlogManager != null && backlogManager.IsOpen)
                return;

            _advanceRequested = true;
        }

        public IEnumerator ShowLine(string speakerName, Color speakerColor, string text, bool isContradiction = false)
        {
            SetVisible(true);

            if (speakerNameText != null)
            {
                bool hasSpeaker = !string.IsNullOrWhiteSpace(speakerName);
                speakerNameText.gameObject.SetActive(hasSpeaker);
                speakerNameText.text = speakerName;
                speakerNameText.color = speakerColor;
            }

            if (continueIndicator != null)
                continueIndicator.SetActive(false);

            _currentFullText = text ?? string.Empty;
            _advanceRequested = false;
            _isWaitingForAdvance = true;

            if (dialogueBodyText != null)
            {
                dialogueBodyText.text = string.Empty;
                int totalChars = _currentFullText.Length;
                for (int i = 0; i < totalChars; i++)
                {
                    if (_advanceRequested)
                    {
                        dialogueBodyText.text = _currentFullText;
                        _advanceRequested = false;
                        break;
                    }

                    dialogueBodyText.text = _currentFullText.Substring(0, i + 1);
                    yield return new WaitForSeconds(secondsPerCharacter);
                }
            }

            if (backlogManager != null)
                backlogManager.AddEntry(speakerName, _currentFullText, isContradiction);

            if (continueIndicator != null)
                continueIndicator.SetActive(true);

            // Wait for player click / Space / Enter to proceed
            _advanceRequested = false;
            while (!_advanceRequested)
                yield return null;

            _isWaitingForAdvance = false;
            _advanceRequested = false;
            if (continueIndicator != null)
                continueIndicator.SetActive(false);
        }
    }
}
