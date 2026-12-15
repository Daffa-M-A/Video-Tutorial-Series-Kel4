using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Modal overlay panel (Tab / Briefcase button) displaying collected Clue Cards (up to 3).
    /// </summary>
    public class CaseBoardUI : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private List<ClueDataSO> allClues = new List<ClueDataSO>();

        [Header("UI References")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Transform cardContainer;
        [SerializeField] private TMP_Text emptyMessageText;

        public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

        public void ConfigureReferences(List<ClueDataSO> clues, GameObject root, Transform container, TMP_Text emptyText)
        {
            allClues = clues ?? new List<ClueDataSO>();
            panelRoot = root;
            cardContainer = container;
            emptyMessageText = emptyText;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void OnEnable()
        {
            var input = GameInputHandler.EnsureInstance();
            input.OnCaseBoardTogglePressed -= TogglePanel;
            input.OnCaseBoardTogglePressed += TogglePanel;
        }

        private void OnDisable()
        {
            if (GameInputHandler.Instance != null)
                GameInputHandler.Instance.OnCaseBoardTogglePressed -= TogglePanel;
        }

        public void TogglePanel()
        {
            if (panelRoot == null) return;
            bool next = !panelRoot.activeSelf;
            panelRoot.SetActive(next);
            if (next) RefreshCards();
        }

        public void ClosePanel()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        public void RefreshCards()
        {
            if (cardContainer == null) return;

            for (int i = cardContainer.childCount - 1; i >= 0; i--)
                Destroy(cardContainer.GetChild(i).gameObject);

            var state = GameStateManager.EnsureInstance();
            var collected = state.CollectedClues;

            if (emptyMessageText != null)
                emptyMessageText.gameObject.SetActive(collected.Count == 0);

            foreach (string clueID in collected)
            {
                ClueDataSO data = FindClue(clueID);
                CreateCardVisual(data, clueID);
            }
        }

        public ClueDataSO FindClue(string clueID)
        {
            foreach (var c in allClues)
            {
                if (c != null && c.clueID == clueID)
                    return c;
            }
            return null;
        }

        private void CreateCardVisual(ClueDataSO data, string fallbackId)
        {
            var cardGo = new GameObject($"ClueCard_{fallbackId}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            cardGo.transform.SetParent(cardContainer, false);

            var le = cardGo.GetComponent<LayoutElement>();
            le.preferredWidth = 380f;
            le.preferredHeight = 420f;

            var bg = cardGo.GetComponent<Image>();
            bg.color = new Color(0.11f, 0.12f, 0.15f, 0.95f);

            var vlg = cardGo.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 16, 16, 16);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            if (data != null && data.icon != null)
            {
                var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                iconGo.transform.SetParent(cardGo.transform, false);
                iconGo.GetComponent<LayoutElement>().preferredHeight = 180f;
                var img = iconGo.GetComponent<Image>();
                img.sprite = data.icon;
                img.preserveAspect = true;
            }

            var titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            titleGo.transform.SetParent(cardGo.transform, false);
            titleGo.GetComponent<LayoutElement>().preferredHeight = 42f;
            var titleTmp = titleGo.GetComponent<TextMeshProUGUI>();
            titleTmp.text = data != null ? data.clueTitle : fallbackId;
            titleTmp.fontSize = 24;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = new Color(0.851f, 0.608f, 0.322f, 1f); // #D99B52

            var descGo = new GameObject("Desc", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            descGo.transform.SetParent(cardGo.transform, false);
            descGo.GetComponent<LayoutElement>().preferredHeight = 140f;
            var descTmp = descGo.GetComponent<TextMeshProUGUI>();
            descTmp.text = data != null ? data.description : "";
            descTmp.fontSize = 18;
            descTmp.alignment = TextAlignmentOptions.TopLeft;
            descTmp.color = new Color(0.918f, 0.886f, 0.827f, 1f); // #EAE2D3
        }
    }
}
