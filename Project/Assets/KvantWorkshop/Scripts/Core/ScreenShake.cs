using System.Collections;
using UnityEngine;

namespace KvantWorkshop
{
    public class ScreenShake : MonoBehaviour
    {
        private static ScreenShake instance;
        private Vector3 originalPosition;
        private Coroutine shakeRoutine;

        private void Awake()
        {
            instance = this;
            originalPosition = transform.position;
        }

        public static void Trigger(float intensity, float duration)
        {
            if (instance != null)
                instance.StartShake(intensity, duration);
        }

        private void StartShake(float intensity, float duration)
        {
            if (shakeRoutine != null)
                StopCoroutine(shakeRoutine);
            shakeRoutine = StartCoroutine(ShakeRoutine(intensity, duration));
        }

        private IEnumerator ShakeRoutine(float intensity, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                float factor = 1f - elapsed / duration;
                Vector3 offset = Random.insideUnitSphere * intensity * factor;
                transform.position = originalPosition + offset;
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            transform.position = originalPosition;
        }
    }
}
