using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Act 3 Final Confrontation panel: opens automatically when Turn 6 ends,
    /// allows selecting 1 collected Clue Card (click or keys 1/2/3) and pressing "Ajukan Tuduhan".
    /// </summary>
    public class DeductionPanelUI : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private VNScriptRunner scriptRunner;
        [SerializeField] private CaseBoardUI caseBoardRef;

        [Header("UI References")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Transform clueListContainer;
        [SerializeField] private Button submitButton;
        [SerializeField] private TMP_Text selectedClueInfoText;

        [Header("Ending Labels")]
        [SerializeField] private string trueEndingLabel = "ending_true";
        [SerializeField] private string badEndingLabel = "ending_bad";

        [Header("Palette")]
        [SerializeField] private Color normalCardColor = new Color(0.11f, 0.12f, 0.15f, 0.95f);
        [SerializeField] private Color selectedCardColor = new Color(0.353f, 0.078f, 0.125f, 0.98f); // #5A1420

        private readonly List<(string clueID, Image bg)> _spawnedCards = new List<(string, Image)>();
        private string _selectedClueID = string.Empty;
        private bool _isOpen;

        public void ConfigureReferences(
            VNScriptRunner runner,
            CaseBoardUI caseBoard,
            GameObject root,
            Transform container,
            Button submitBtn,
            TMP_Text infoText)
        {
            scriptRunner = runner;
            caseBoardRef = caseBoard;
            panelRoot = root;
            clueListContainer = container;
            submitButton = submitBtn;
            selectedClueInfoText = infoText;

            BindEvents();
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void Start()
        {
            BindEvents();
        }

        private void BindEvents()
        {
            if (scriptRunner != null)
            {
                scriptRunner.OnDeductionRequested -= OpenDeductionPanel;
                scriptRunner.OnDeductionRequested += OpenDeductionPanel;
            }

            if (submitButton != null)
            {
                submitButton.onClick.RemoveAllListeners();
                submitButton.onClick.AddListener(SubmitSelectedClue);
            }
        }

        private void OnEnable()
        {
            var input = GameInputHandler.EnsureInstance();
            input.OnChoiceNumberPressed -= HandleNumberShortcut;
            input.OnChoiceNumberPressed += HandleNumberShortcut;
        }

        private void OnDisable()
        {
            if (GameInputHandler.Instance != null)
                GameInputHandler.Instance.OnChoiceNumberPressed -= HandleNumberShortcut;
        }

        public void OpenDeductionPanel()
        {
            _isOpen = true;
            _selectedClueID = string.Empty;
            if (panelRoot != null) panelRoot.SetActive(true);
            PopulateClues();
            UpdateSelectionUI();
        }

        private void PopulateClues()
        {
            _spawnedCards.Clear();
            if (clueListContainer == null) return;

            for (int i = clueListContainer.childCount - 1; i >= 0; i--)
                Destroy(clueListContainer.GetChild(i).gameObject);

            var clues = GameStateManager.EnsureInstance().CollectedClues;
            for (int i = 0; i < clues.Count; i++)
            {
                string clueID = clues[i];
                ClueDataSO data = caseBoardRef != null ? caseBoardRef.FindClue(clueID) : null;

                var cardGo = new GameObject($"DeductionCard_{i + 1}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
                cardGo.transform.SetParent(clueListContainer, false);

                var le = cardGo.GetComponent<LayoutElement>();
                le.preferredWidth = 360f;
                le.preferredHeight = 220f;

                var bg = cardGo.GetComponent<Image>();
                bg.color = normalCardColor;

                var txtGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
                txtGo.transform.SetParent(cardGo.transform, false);
                var tr = txtGo.GetComponent<RectTransform>();
                tr.anchorMin = Vector2.zero;
                tr.anchorMax = Vector2.one;
                tr.offsetMin = new Vector2(16, 16);
                tr.offsetMax = new Vector2(-16, -16);

                var tmp = txtGo.GetComponent<TextMeshProUGUI>();
                string title = data != null ? data.clueTitle : clueID;
                string desc = data != null ? data.description : "";
                tmp.text = $"<b>{i + 1}. {title}</b>\n<size=18>{desc}</size>";
                tmp.fontSize = 22;
                tmp.color = new Color(0.918f, 0.886f, 0.827f, 1f);

                int idx = i;
                cardGo.GetComponent<Button>().onClick.AddListener(() => SelectCardIndex(idx));
                _spawnedCards.Add((clueID, bg));
            }
        }

        private void HandleNumberShortcut(int index)
        {
            if (!_isOpen) return;
            SelectCardIndex(index);
        }

        private void SelectCardIndex(int index)
        {
            if (index < 0 || index >= _spawnedCards.Count) return;
            _selectedClueID = _spawnedCards[index].clueID;
            UpdateSelectionUI();
        }

        private void UpdateSelectionUI()
        {
            for (int i = 0; i < _spawnedCards.Count; i++)
            {
                bool isSel = _spawnedCards[i].clueID == _selectedClueID;
                if (_spawnedCards[i].bg != null)
                    _spawnedCards[i].bg.color = isSel ? selectedCardColor : normalCardColor;
            }

            if (submitButton != null)
                submitButton.interactable = !string.IsNullOrEmpty(_selectedClueID);

            if (selectedClueInfoText != null)
                selectedClueInfoText.text = string.IsNullOrEmpty(_selectedClueID)
                    ? "Pilih 1 Bukti Utama untuk diajukan kepada Madame Elise Voss."
                    : $"Bukti Terpilih: {_selectedClueID}";
        }

        public void SubmitSelectedClue()
        {
            if (string.IsNullOrEmpty(_selectedClueID)) return;

            _isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);

            EndingType ending = GameStateManager.EnsureInstance().SubmitEvidenceAndEvaluate(_selectedClueID);
            if (scriptRunner != null)
            {
                string label = ending == EndingType.TrueEnding ? trueEndingLabel : badEndingLabel;
                scriptRunner.StartAtLabel(label);
            }
        }
    }
}
