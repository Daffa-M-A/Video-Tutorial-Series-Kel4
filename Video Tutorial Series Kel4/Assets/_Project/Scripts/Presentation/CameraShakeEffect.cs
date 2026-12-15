using System.Collections;
using UnityEngine;

namespace HouseOfSecret
{
    /// <summary>
    /// Shakes the Main Camera (synced with Screen Space - Camera Canvas) for gunshot & glass shatter moments.
    /// </summary>
    public class CameraShakeEffect : MonoBehaviour
    {
        private Vector3 _originalLocalPos;
        private Coroutine _shakeRoutine;

        private void Awake()
        {
            _originalLocalPos = transform.localPosition;
        }

        public void TriggerShake(float intensity = 0.25f, float duration = 0.35f)
        {
            if (_shakeRoutine != null)
            {
                StopCoroutine(_shakeRoutine);
                transform.localPosition = _originalLocalPos;
            }

            // Convert pixel-ish intensity from VN command into world-unit camera offset
            float worldMag = intensity > 2f ? intensity * 0.02f : intensity;
            _shakeRoutine = StartCoroutine(ShakeRoutine(worldMag, duration));
        }

        private IEnumerator ShakeRoutine(float magnitude, float duration)
        {
            _originalLocalPos = transform.localPosition;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float damper = 1f - Mathf.Clamp01(elapsed / duration);
                float x = Random.Range(-1f, 1f) * magnitude * damper;
                float y = Random.Range(-1f, 1f) * magnitude * damper;
                transform.localPosition = _originalLocalPos + new Vector3(x, y, 0f);
                yield return null;
            }

            transform.localPosition = _originalLocalPos;
            _shakeRoutine = null;
        }
    }
}
