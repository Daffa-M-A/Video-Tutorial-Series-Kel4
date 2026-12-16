using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Dynamically instantiates branching `menu` choice buttons into a VerticalLayoutGroup,
    /// handles clue-gated options, and listens to 1/2/3 keyboard shortcuts.
    /// </summary>
    public class ChoiceHandler : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject choiceContainerRoot;
        [SerializeField] private Transform buttonParent;
        [SerializeField] private Button choiceButtonPrefab;
        [SerializeField] private Sprite choiceButtonSprite;

        [Header("Palette")]
        [SerializeField] private Color normalBgColor = new Color(0.353f, 0.078f, 0.125f, 0.92f); // #5A1420 Crimson Velvet
        [SerializeField] private Color lockedBgColor = new Color(0.15f, 0.16f, 0.18f, 0.7f);
        [SerializeField] private Color textColor = new Color(0.918f, 0.886f, 0.827f, 1f); // #EAE2D3 Gilded Ivory
        [SerializeField] private Color spriteTextColor = new Color(0.071f, 0.078f, 0.094f, 1f); // #121418 Abyssal Black

        private readonly List<(VNMenuOption option, bool unlocked)> _currentOptions =
            new List<(VNMenuOption, bool)>();
        private Action<VNMenuOption> _onChoiceSelected;
        private bool _isWaitingForChoice;

        public void ConfigureReferences(GameObject containerRoot, Transform parent, Button buttonPrefab = null, Sprite bgSprite = null)
        {
            choiceContainerRoot = containerRoot;
            buttonParent = parent;
            choiceButtonPrefab = buttonPrefab;
            choiceButtonSprite = bgSprite;
            if (choiceContainerRoot != null)
                choiceContainerRoot.SetActive(false);
        }

        private void OnEnable()
        {
            var input = GameInputHandler.EnsureInstance();
            input.OnChoiceNumberPressed -= HandleShortcut;
            input.OnChoiceNumberPressed += HandleShortcut;
        }

        private void OnDisable()
        {
            if (GameInputHandler.Instance != null)
                GameInputHandler.Instance.OnChoiceNumberPressed -= HandleShortcut;
        }

        public void ShowChoices(List<VNMenuOption> options, Action<VNMenuOption> onSelected)
        {
            ClearButtons();
            _currentOptions.Clear();
            _onChoiceSelected = onSelected;
            _isWaitingForChoice = true;

            if (choiceContainerRoot != null)
                choiceContainerRoot.SetActive(true);

            var state = GameStateManager.Instance;
            for (int i = 0; i < options.Count; i++)
            {
                VNMenuOption opt = options[i];
                bool unlocked = string.IsNullOrEmpty(opt.RequiredClueID) ||
                                (state != null && state.HasClue(opt.RequiredClueID));

                _currentOptions.Add((opt, unlocked));

                Button btn = CreateChoiceButton(i, opt, unlocked);
                int capturedIndex = i;
                btn.interactable = unlocked;
                btn.onClick.AddListener(() => SelectIndex(capturedIndex));
            }
        }

        private void HandleShortcut(int index)
        {
            if (!_isWaitingForChoice) return;
            if (index < 0 || index >= _currentOptions.Count) return;
            if (!_currentOptions[index].unlocked) return;

            SelectIndex(index);
        }

        private void SelectIndex(int index)
        {
            if (!_isWaitingForChoice) return;
            _isWaitingForChoice = false;

            VNMenuOption chosen = _currentOptions[index].option;
            ClearButtons();
            if (choiceContainerRoot != null)
                choiceContainerRoot.SetActive(false);

            var cb = _onChoiceSelected;
            _onChoiceSelected = null;
            cb?.Invoke(chosen);
        }

        private Button CreateChoiceButton(int index, VNMenuOption opt, bool unlocked)
        {
            Button btn;
            TMP_Text labelTmp;

            if (choiceButtonPrefab != null)
            {
                btn = Instantiate(choiceButtonPrefab, buttonParent);
                labelTmp = btn.GetComponentInChildren<TMP_Text>();
            }
            else
            {
                var go = new GameObject($"ChoiceBtn_{index + 1}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
                go.transform.SetParent(buttonParent, false);

                var le = go.GetComponent<LayoutElement>();
                le.minHeight = 68f;
                le.preferredHeight = 74f;

                var img = go.GetComponent<Image>();
                if (choiceButtonSprite != null)
                {
                    img.sprite = choiceButtonSprite;
                    img.color = unlocked ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.8f);
                }
                else
                {
                    img.color = unlocked ? normalBgColor : lockedBgColor;
                }

                btn = go.GetComponent<Button>();

                var textGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
                textGo.transform.SetParent(go.transform, false);
                var tr = textGo.GetComponent<RectTransform>();
                tr.anchorMin = Vector2.zero;
                tr.anchorMax = Vector2.one;
                tr.offsetMin = new Vector2(44f, 10f);
                tr.offsetMax = new Vector2(-44f, -10f);

                labelTmp = textGo.GetComponent<TextMeshProUGUI>();
                labelTmp.fontSize = 25;
                labelTmp.fontStyle = FontStyles.Bold;
                labelTmp.alignment = TextAlignmentOptions.MidlineLeft;
                Color activeTxt = choiceButtonSprite != null ? spriteTextColor : textColor;
                labelTmp.color = unlocked ? activeTxt : new Color(0.35f, 0.35f, 0.35f, 0.85f);
            }

            if (labelTmp != null)
            {
                string prefix = $"{index + 1}. ";
                string lockSuffix = unlocked ? "" : $"  [Butuh Bukti: {opt.RequiredClueID}]";
                labelTmp.text = $"{prefix}{opt.Label}{lockSuffix}";
            }

            return btn;
        }

        private void ClearButtons()
        {
            if (buttonParent == null) return;
            for (int i = buttonParent.childCount - 1; i >= 0; i--)
                Destroy(buttonParent.GetChild(i).gameObject);
        }
    }
}
