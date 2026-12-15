using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    [Serializable]
    public class BacklogEntry
    {
        public string SpeakerName;
        public string DialogueText;
        public bool IsContradiction;
    }

    /// <summary>
    /// Stores dialogue history and renders the Backlog overlay panel.
    /// Automatically highlights contradiction lines when Nora's Deduction route is active.
    /// </summary>
    public class BacklogManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject backlogPanelRoot;
        [SerializeField] private Transform entryContainer;
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private TMP_Text entryPrefab;

        [Header("Styling")]
        [SerializeField] private Color normalTextColor = new Color(0.918f, 0.886f, 0.827f, 1f); // #EAE2D3
        [SerializeField] private Color contradictionColor = new Color(0.851f, 0.608f, 0.322f, 1f); // #D99B52

        private readonly List<BacklogEntry> _entries = new List<BacklogEntry>();
        public IReadOnlyList<BacklogEntry> Entries => _entries;
        public bool IsOpen => backlogPanelRoot != null && backlogPanelRoot.activeSelf;

        public void ConfigureReferences(GameObject panelRoot, Transform container, ScrollRect scroll)
        {
            backlogPanelRoot = panelRoot;
            entryContainer = container;
            scrollRect = scroll;
            if (backlogPanelRoot != null)
                backlogPanelRoot.SetActive(false);
        }

        private void OnEnable()
        {
            var input = GameInputHandler.EnsureInstance();
            input.OnBacklogTogglePressed -= TogglePanel;
            input.OnBacklogTogglePressed += TogglePanel;
        }

        private void OnDisable()
        {
            if (GameInputHandler.Instance != null)
                GameInputHandler.Instance.OnBacklogTogglePressed -= TogglePanel;
        }

        public void AddEntry(string speakerName, string dialogueText, bool isContradiction = false)
        {
            var entry = new BacklogEntry
            {
                SpeakerName = speakerName,
                DialogueText = dialogueText,
                IsContradiction = isContradiction
            };
            _entries.Add(entry);

            if (IsOpen)
                RefreshUI();
        }

        public void ClearHistory()
        {
            _entries.Clear();
            if (IsOpen)
                RefreshUI();
        }

        public void TogglePanel()
        {
            if (backlogPanelRoot == null) return;
            bool nextState = !backlogPanelRoot.activeSelf;
            backlogPanelRoot.SetActive(nextState);
            if (nextState)
                RefreshUI();
        }

        public void ClosePanel()
        {
            if (backlogPanelRoot != null)
                backlogPanelRoot.SetActive(false);
        }

        private void RefreshUI()
        {
            if (entryContainer == null) return;

            for (int i = entryContainer.childCount - 1; i >= 0; i--)
                Destroy(entryContainer.GetChild(i).gameObject);

            bool isNoraRoute = GameStateManager.Instance != null &&
                               GameStateManager.Instance.SelectedRoute == PlayerRoute.Nora;

            foreach (var entry in _entries)
            {
                TMP_Text item = CreateEntryText();
                bool highlightContradiction = entry.IsContradiction && isNoraRoute;

                string prefix = string.IsNullOrEmpty(entry.SpeakerName) ? "" : $"<b>{entry.SpeakerName}:</b> ";
                string badge = highlightContradiction ? " <color=#D99B52>[KONTRADIKSI — DEDUCTION]</color>" : "";

                item.text = $"{prefix}{entry.DialogueText}{badge}";
                item.color = highlightContradiction ? contradictionColor : normalTextColor;
            }

            if (scrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                scrollRect.verticalNormalizedPosition = 0f;
            }
        }

        private TMP_Text CreateEntryText()
        {
            if (entryPrefab != null)
                return Instantiate(entryPrefab, entryContainer);

            var go = new GameObject("BacklogEntry", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(entryContainer, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.fontSize = 24;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            return tmp;
        }
    }
}
