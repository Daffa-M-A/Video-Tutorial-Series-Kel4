using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Handles smooth fade-to-black transitions between Unity scenes.
    /// </summary>
    public class SceneTransitioner : MonoBehaviour
    {
        public static SceneTransitioner Instance { get; private set; }

        [SerializeField] private float fadeDuration = 0.4f;
        private CanvasGroup _fadeGroup;
        private bool _isTransitioning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildFadeOverlay();
        }

        public static SceneTransitioner EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("SceneTransitioner");
            return go.AddComponent<SceneTransitioner>();
        }

        private void BuildFadeOverlay()
        {
            var canvasGo = new GameObject("TransitionCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;

            var imgGo = new GameObject("FadeOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            imgGo.transform.SetParent(canvasGo.transform, false);

            var rect = imgGo.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var img = imgGo.GetComponent<Image>();
            img.color = new Color(0.071f, 0.078f, 0.094f, 1f); // #121418 Abyssal Black
            img.raycastTarget = false;

            _fadeGroup = imgGo.GetComponent<CanvasGroup>();
            _fadeGroup.alpha = 0f;
            _fadeGroup.blocksRaycasts = false;
        }

        public void LoadScene(string sceneName)
        {
            if (_isTransitioning) return;
            StartCoroutine(TransitionRoutine(sceneName));
        }

        private IEnumerator TransitionRoutine(string sceneName)
        {
            _isTransitioning = true;
            _fadeGroup.blocksRaycasts = true;

            yield return Fade(0f, 1f);
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            while (op != null && !op.isDone)
                yield return null;

            yield return Fade(1f, 0f);
            _fadeGroup.blocksRaycasts = false;
            _isTransitioning = false;
        }

        private IEnumerator Fade(float from, float to)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _fadeGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / fadeDuration));
                yield return null;
            }
            _fadeGroup.alpha = to;
        }
    }
}
