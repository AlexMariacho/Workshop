using UnityEngine;
using UnityEngine.UI;

namespace KvantWorkshop
{
    public class ScorePopup : MonoBehaviour
    {
        [SerializeField] private Text _text;
        [SerializeField] private float _duration = 0.6f;
        [SerializeField] private float _floatDistance = 1.2f;

        private float _elapsed;
        private Vector3 _startPosition;

        public void Initialize(int score, Color color, Vector3 worldPosition)
        {
            if (_text != null)
            {
                _text.text = $"+{score}";
                _text.color = new Color(color.r, color.g, color.b, 1f);
            }

            transform.position = worldPosition;
            _startPosition = worldPosition;
            _elapsed = 0f;
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            var t = _elapsed / _duration;

            transform.position = _startPosition + Vector3.up * (_floatDistance * t);

            if (_text != null)
            {
                var color = _text.color;
                color.a = 1f - t;
                _text.color = color;
            }

            if (t >= 1f)
                Destroy(gameObject);
        }
    }
}
