using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Interrogation HUD: Composure Gauge (0..100, #5C6F7E -> #5A1420 at <= 30),
    /// Turn Counter ("Sisa Waktu: X Giliran"), and Title Card overlay.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Composure Gauge")]
        [SerializeField] private Slider composureSlider;
        [SerializeField] private Image composureFillImage;
        [SerializeField] private TMP_Text composureValueText;

        [Header("Turn Counter")]
        [SerializeField] private TMP_Text turnCounterText;

        [Header("Title Card Overlay")]
        [SerializeField] private GameObject titleCardRoot;
        [SerializeField] private TMP_Text titleCardText;

        [Header("Palette")]
        [SerializeField] private Color calmColor = new Color(0.361f, 0.435f, 0.494f, 1f);     // #5C6F7E Silver Mirror
        [SerializeField] private Color criticalColor = new Color(0.353f, 0.078f, 0.125f, 1f); // #5A1420 Crimson Velvet

        public void ConfigureReferences(
            Slider slider,
            Image fillImg,
            TMP_Text compText,
            TMP_Text turnText,
            GameObject titleRoot,
            TMP_Text titleText)
        {
            composureSlider = slider;
            composureFillImage = fillImg;
            composureValueText = compText;
            turnCounterText = turnText;
            titleCardRoot = titleRoot;
            titleCardText = titleText;

            if (titleCardRoot != null)
                titleCardRoot.SetActive(false);

            RefreshAll();
        }

        private void OnEnable()
        {
            var state = GameStateManager.EnsureInstance();
            state.OnComposureChanged += HandleComposureChanged;
            state.OnTurnsChanged += HandleTurnsChanged;
            RefreshAll();
        }

        private void OnDisable()
        {
            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.OnComposureChanged -= HandleComposureChanged;
                GameStateManager.Instance.OnTurnsChanged -= HandleTurnsChanged;
            }
        }

        public void RefreshAll()
        {
            var state = GameStateManager.EnsureInstance();
            HandleComposureChanged(state.ComposureScore, 0);
            HandleTurnsChanged(state.RemainingTurns);
        }

        private void HandleComposureChanged(int newScore, int delta)
        {
            if (composureSlider != null)
            {
                composureSlider.minValue = GameStateLogic.MinComposure;
                composureSlider.maxValue = GameStateLogic.MaxComposure;
                composureSlider.value = newScore;
            }

            if (composureFillImage != null)
                composureFillImage.color = newScore <= GameStateLogic.CriticalComposureThreshold ? criticalColor : calmColor;

            if (composureValueText != null)
                composureValueText.text = $"Composure: {newScore}/100";
        }

        private void HandleTurnsChanged(int remainingTurns)
        {
            if (turnCounterText != null)
                turnCounterText.text = $"Sisa Waktu: {remainingTurns} Giliran";
        }

        public void ShowTitleCard(string title)
        {
            if (titleCardRoot == null) return;
            StopAllCoroutines();
            StartCoroutine(TitleCardRoutine(title));
        }

        private IEnumerator TitleCardRoutine(string title)
        {
            if (titleCardText != null)
                titleCardText.text = string.IsNullOrEmpty(title) ? "HOUSE OF SECRET" : title;

            titleCardRoot.SetActive(true);
            yield return new WaitForSeconds(2.0f);
            titleCardRoot.SetActive(false);
        }
    }
}
