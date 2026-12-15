using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Controls Mirror Mode toggling (M key or UI button):
    /// cross-fades BG_Ballroom_Real <-> BG_Ballroom_Mirror and activates mirror-only hotspots.
    /// </summary>
    public class MirrorModeController : MonoBehaviour
    {
        [Header("Backgrounds")]
        [SerializeField] private Image backgroundPrimary;
        [SerializeField] private Image backgroundOverlay;
        [SerializeField] private Sprite realBallroomSprite;
        [SerializeField] private Sprite mirrorBallroomSprite;
        [SerializeField] private float crossfadeDuration = 0.3f;

        [Header("Mirror Hotspots & Indicator")]
        [SerializeField] private GameObject realHotspotsGroup;
        [SerializeField] private GameObject mirrorHotspotsGroup;
        [SerializeField] private Image mirrorToggleButtonImage;

        [Header("Palette")]
        [SerializeField] private Color inactiveIconColor = new Color(0.361f, 0.435f, 0.494f, 0.85f); // #5C6F7E
        [SerializeField] private Color activeIconColor = new Color(0.851f, 0.608f, 0.322f, 1f);      // #D99B52

        private bool _canToggle;
        private Coroutine _fadeRoutine;

        public void ConfigureReferences(
            Image bgPrimary,
            Image bgOverlay,
            Sprite realSprite,
            Sprite mirrorSprite,
            GameObject realGroup,
            GameObject mirrorGroup,
            Image toggleIcon)
        {
            backgroundPrimary = bgPrimary;
            backgroundOverlay = bgOverlay;
            realBallroomSprite = realSprite;
            mirrorBallroomSprite = mirrorSprite;
            realHotspotsGroup = realGroup;
            mirrorHotspotsGroup = mirrorGroup;
            mirrorToggleButtonImage = toggleIcon;
            ApplyVisualState(false, immediate: true);
        }

        private void OnEnable()
        {
            var input = GameInputHandler.EnsureInstance();
            input.OnMirrorTogglePressed -= ToggleMirrorMode;
            input.OnMirrorTogglePressed += ToggleMirrorMode;
        }

        private void OnDisable()
        {
            if (GameInputHandler.Instance != null)
                GameInputHandler.Instance.OnMirrorTogglePressed -= ToggleMirrorMode;
        }

        public void SetToggleEnabled(bool enabled)
        {
            _canToggle = enabled;
            if (!enabled)
                SetMirrorMode(false, immediate: true);
        }

        public void ToggleMirrorMode()
        {
            if (!_canToggle) return;
            var state = GameStateManager.EnsureInstance();
            bool next = state.ToggleMirrorMode();
            ApplyVisualState(next, immediate: false);
        }

        public void SetMirrorMode(bool active, bool immediate = false)
        {
            var state = GameStateManager.EnsureInstance();
            state.SetMirrorMode(active);
            ApplyVisualState(active, immediate);
        }

        private void ApplyVisualState(bool mirrorActive, bool immediate)
        {
            if (realHotspotsGroup != null)
                realHotspotsGroup.SetActive(_canToggle && !mirrorActive);

            if (mirrorHotspotsGroup != null)
                mirrorHotspotsGroup.SetActive(_canToggle && mirrorActive);

            if (mirrorToggleButtonImage != null)
                mirrorToggleButtonImage.color = mirrorActive ? activeIconColor : inactiveIconColor;

            Sprite target = mirrorActive ? mirrorBallroomSprite : realBallroomSprite;
            if (backgroundPrimary == null || target == null) return;

            if (immediate || backgroundOverlay == null)
            {
                backgroundPrimary.sprite = target;
                return;
            }

            if (_fadeRoutine != null) StopCoroutine(_fadeRoutine);
            _fadeRoutine = StartCoroutine(CrossfadeRoutine(target));
        }

        private IEnumerator CrossfadeRoutine(Sprite target)
        {
            backgroundOverlay.sprite = target;
            backgroundOverlay.color = new Color(1f, 1f, 1f, 0f);
            backgroundOverlay.enabled = true;

            float elapsed = 0f;
            while (elapsed < crossfadeDuration)
            {
                elapsed += Time.deltaTime;
                backgroundOverlay.color = new Color(1f, 1f, 1f, Mathf.Clamp01(elapsed / crossfadeDuration));
                yield return null;
            }

            backgroundPrimary.sprite = target;
            backgroundOverlay.enabled = false;
            _fadeRoutine = null;
        }
    }
}
