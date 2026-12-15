using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Controls a single character visual on the VN stage:
    /// smooth 0.15s expression cross-fade, fade-in/out, and micro-shake on heavy composure hits.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class CharacterExpressionController : MonoBehaviour
    {
        [SerializeField] private Image primaryImage;
        [SerializeField] private Image crossfadeOverlayImage;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float expressionFadeDuration = 0.15f;
        [SerializeField] private float showHideDuration = 0.25f;

        private RectTransform _rect;
        private Coroutine _activeFade;
        private Coroutine _activeShake;
        private Vector2 _baseAnchoredPos;

        public string CharacterID { get; private set; }
        public string CurrentExpression { get; private set; }

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            EnsureComponents();
        }

        private void EnsureComponents()
        {
            if (_rect == null)
                _rect = GetComponent<RectTransform>();

            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                    canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            if (primaryImage == null)
            {
                primaryImage = GetComponent<Image>();
                if (primaryImage == null)
                    primaryImage = gameObject.AddComponent<Image>();
                primaryImage.preserveAspect = true;
                primaryImage.raycastTarget = false;
            }

            if (crossfadeOverlayImage == null)
            {
                var overlayGo = new GameObject("CrossfadeOverlay", typeof(RectTransform), typeof(Image));
                overlayGo.transform.SetParent(transform, false);
                var overlayRect = overlayGo.GetComponent<RectTransform>();
                overlayRect.anchorMin = Vector2.zero;
                overlayRect.anchorMax = Vector2.one;
                overlayRect.offsetMin = Vector2.zero;
                overlayRect.offsetMax = Vector2.zero;

                crossfadeOverlayImage = overlayGo.GetComponent<Image>();
                crossfadeOverlayImage.preserveAspect = true;
                crossfadeOverlayImage.raycastTarget = false;
                crossfadeOverlayImage.color = new Color(1f, 1f, 1f, 0f);
                crossfadeOverlayImage.enabled = false;
            }
        }

        public void Initialize(string charID, Sprite initialSprite, string expressionKey, Vector2 anchoredPosition)
        {
            EnsureComponents();
            CharacterID = charID;
            CurrentExpression = expressionKey;
            _baseAnchoredPos = anchoredPosition;
            _rect.anchoredPosition = anchoredPosition;

            primaryImage.sprite = initialSprite;
            primaryImage.color = Color.white;
            crossfadeOverlayImage.enabled = false;
            canvasGroup.alpha = 0f;
        }

        public IEnumerator FadeIn(VNTransitionType transition)
        {
            EnsureComponents();
            float dur = transition == VNTransitionType.None ? 0f : showHideDuration;
            if (dur <= 0f)
            {
                canvasGroup.alpha = 1f;
                yield break;
            }

            float elapsed = 0f;
            float start = canvasGroup.alpha;
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(start, 1f, elapsed / dur);
                yield return null;
            }
            canvasGroup.alpha = 1f;
        }

        public IEnumerator FadeOut(VNTransitionType transition)
        {
            EnsureComponents();
            float dur = transition == VNTransitionType.None ? 0f : showHideDuration;
            if (dur <= 0f)
            {
                canvasGroup.alpha = 0f;
                yield break;
            }

            float elapsed = 0f;
            float start = canvasGroup.alpha;
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(start, 0f, elapsed / dur);
                yield return null;
            }
            canvasGroup.alpha = 0f;
        }

        public void MoveTo(Vector2 targetPos)
        {
            _baseAnchoredPos = targetPos;
            if (_rect != null)
                _rect.anchoredPosition = targetPos;
        }

        public void SetExpression(Sprite newSprite, string expressionKey, VNTransitionType transition)
        {
            EnsureComponents();
            CurrentExpression = expressionKey;

            if (primaryImage.sprite == newSprite || transition == VNTransitionType.None)
            {
                primaryImage.sprite = newSprite;
                if (transition == VNTransitionType.Shake)
                    TriggerMicroShake();
                return;
            }

            if (_activeFade != null) StopCoroutine(_activeFade);
            _activeFade = StartCoroutine(CrossfadeRoutine(newSprite));

            if (transition == VNTransitionType.Shake)
                TriggerMicroShake();
        }

        public void TriggerMicroShake(float magnitude = 14f, float duration = 0.25f)
        {
            if (_activeShake != null) StopCoroutine(_activeShake);
            _activeShake = StartCoroutine(MicroShakeRoutine(magnitude, duration));
        }

        private IEnumerator CrossfadeRoutine(Sprite newSprite)
        {
            crossfadeOverlayImage.sprite = newSprite;
            crossfadeOverlayImage.color = new Color(1f, 1f, 1f, 0f);
            crossfadeOverlayImage.enabled = true;

            float elapsed = 0f;
            while (elapsed < expressionFadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / expressionFadeDuration);
                crossfadeOverlayImage.color = new Color(1f, 1f, 1f, t);
                yield return null;
            }

            primaryImage.sprite = newSprite;
            crossfadeOverlayImage.enabled = false;
            _activeFade = null;
        }

        private IEnumerator MicroShakeRoutine(float magnitude, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float damper = 1f - (elapsed / duration);
                float offsetX = Random.Range(-1f, 1f) * magnitude * damper;
                float offsetY = Random.Range(-0.4f, 0.4f) * magnitude * damper;
                _rect.anchoredPosition = _baseAnchoredPos + new Vector2(offsetX, offsetY);
                yield return null;
            }
            _rect.anchoredPosition = _baseAnchoredPos;
            _activeShake = null;
        }
    }
}
