using System.Collections;
using UnityEngine;

namespace KvantWorkshop
{
    [RequireComponent(typeof(CanvasGroup))]
    [RequireComponent(typeof(RectTransform))]
    public class UIPanel : MonoBehaviour
    {
        [SerializeField] private float _transitionDuration = 0.2f;

        private CanvasGroup _canvasGroup;
        private RectTransform _rectTransform;
        private Coroutine _transitionRoutine;

        public bool IsVisible { get; private set; }

private void Awake()
{
    _canvasGroup = GetComponent<CanvasGroup>();
    _rectTransform = GetComponent<RectTransform>();
    _canvasGroup.alpha = 0f;
    _canvasGroup.interactable = false;
    _canvasGroup.blocksRaycasts = false;
    _rectTransform.localScale = Vector3.one * 0.9f;
    IsVisible = false;
}

public void Show()
{
    if (IsVisible)
        return;

    IsVisible = true;
    _canvasGroup.interactable = true;
    _canvasGroup.blocksRaycasts = true;

    if (_transitionRoutine != null)
        StopCoroutine(_transitionRoutine);

    _transitionRoutine = StartCoroutine(TransitionRoutine(_canvasGroup.alpha, 1f));
}

public void Hide()
{
    if (!IsVisible)
        return;

    IsVisible = false;
    _canvasGroup.interactable = false;
    _canvasGroup.blocksRaycasts = false;

    if (_transitionRoutine != null)
        StopCoroutine(_transitionRoutine);

    _transitionRoutine = StartCoroutine(HideRoutine());
}

private System.Collections.IEnumerator TransitionRoutine(float from, float to)
{
    var elapsed = 0f;

    while (elapsed < _transitionDuration)
    {
        elapsed += Time.unscaledDeltaTime;
        var t = elapsed / _transitionDuration;

        _canvasGroup.alpha = Mathf.Lerp(from, to, t);
        _rectTransform.localScale = Vector3.Lerp(Vector3.one * 0.9f, Vector3.one, t);

        yield return null;
    }

    _canvasGroup.alpha = to;
    _rectTransform.localScale = Vector3.one;
    _transitionRoutine = null;
}

private System.Collections.IEnumerator HideRoutine()
{
    var elapsed = 0f;
    var startAlpha = _canvasGroup.alpha;

    while (elapsed < _transitionDuration)
    {
        elapsed += Time.unscaledDeltaTime;
        var t = elapsed / _transitionDuration;

        _canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
        _rectTransform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 0.9f, t);

        yield return null;
    }

    _canvasGroup.alpha = 0f;
    _rectTransform.localScale = Vector3.one * 0.9f;
    _transitionRoutine = null;
}

public void HideImmediate()
{
    if (_transitionRoutine != null)
    {
        StopCoroutine(_transitionRoutine);
        _transitionRoutine = null;
    }

    _canvasGroup.alpha = 0f;
    _canvasGroup.interactable = false;
    _canvasGroup.blocksRaycasts = false;
    _rectTransform.localScale = Vector3.one * 0.9f;
    IsVisible = false;
}
    }
}
