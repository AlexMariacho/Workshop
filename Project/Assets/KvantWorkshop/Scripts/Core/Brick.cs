using System;
using System.Collections;
using UnityEngine;

namespace KvantWorkshop
{
    public enum BrickType
    {
        Normal = 1,
        Tough = 2
    }

    public class Brick : MonoBehaviour
    {
        [SerializeField] private BrickType _brickType = BrickType.Normal;
        [SerializeField] private Color _toughDamagedColor = new Color(0.5f, 0.3f, 0.7f, 1f);
        [SerializeField] private GameObject _destroyParticlesPrefab;
        [SerializeField] private ScorePopup _scorePopupPrefab;

        [Header("Hit Feedback")]
        [SerializeField] private float _flashDuration = 0.08f;
        [SerializeField] private float _punchScale = 1.15f;
        [SerializeField] private float _punchDuration = 0.1f;

        public BrickType Type => _brickType;
        public int MaxHP => _brickType == BrickType.Normal ? 1 : 2;
        public int ScoreValue => _brickType == BrickType.Normal ? 100 : 250;
        public int CurrentHP { get; private set; }

        public event Action<Brick> OnDestroyed;

        private MeshRenderer _renderer;
        private Material _material;
        private Color _originalColor;
        private Vector3 _originalScale;
        private Coroutine _flashRoutine;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            if (_renderer != null)
            {
                _material = _renderer.material;
                _originalColor = _material.color;
            }

            _originalScale = transform.localScale;
            CurrentHP = MaxHP;
        }

        public void ApplyDamage()
        {
            var isDestroyed = CurrentHP <= 1;
            CurrentHP--;

            PlayHitFeedback(isDestroyed);

            if (CurrentHP <= 0)
            {
                DestroyBrick();
            }
        }

        private void PlayHitFeedback(bool isDestroyed)
        {
            if (_flashRoutine != null)
                StopCoroutine(_flashRoutine);

            _flashRoutine = StartCoroutine(FlashAndPunchRoutine(isDestroyed));
        }

        private IEnumerator FlashAndPunchRoutine(bool isDestroyed)
        {
            Color targetColor;
            if (isDestroyed)
            {
                targetColor = _originalColor;
            }
            else if (_brickType == BrickType.Tough)
            {
                targetColor = _toughDamagedColor;
            }
            else
            {
                targetColor = _originalColor;
            }

            if (_material != null)
                _material.color = Color.white;

            var targetScale = _originalScale * _punchScale;
            transform.localScale = targetScale;

            yield return new WaitForSeconds(_flashDuration);

            if (_material != null)
                _material.color = targetColor;

            var elapsed = 0f;
            while (elapsed < _punchDuration - _flashDuration)
            {
                elapsed += Time.deltaTime;
                var t = (elapsed + _flashDuration) / _punchDuration;
                transform.localScale = Vector3.Lerp(targetScale, _originalScale, t);
                yield return null;
            }

            transform.localScale = _originalScale;
        }

        private void DestroyBrick()
        {
            if (_destroyParticlesPrefab != null)
            {
                var particles = Instantiate(_destroyParticlesPrefab, transform.position, Quaternion.identity);
                var particleSystem = particles.GetComponent<ParticleSystem>();
                if (particleSystem != null)
                {
                    var main = particleSystem.main;
                    if (_material != null)
                        main.startColor = _originalColor;

                    particleSystem.Play();
                    Destroy(particles, particleSystem.main.duration + particleSystem.main.startLifetime.constantMax);
                }
                else
                {
                    Destroy(particles, 2f);
                }
            }

            if (_scorePopupPrefab != null)
            {
                var popup = Instantiate(_scorePopupPrefab, transform.position, Quaternion.identity);
                if (_material != null)
                    popup.Initialize(ScoreValue, _originalColor, transform.position);
            }

            OnDestroyed?.Invoke(this);
            DestroyImmediate(gameObject);
        }

        public void SetType(BrickType type, Color color)
        {
            _brickType = type;
            CurrentHP = MaxHP;

            if (_renderer != null && _material != null)
            {
                _material.color = color;
                _originalColor = color;
            }
        }

        private void OnDestroy()
        {
            if (_material != null && _material != _renderer?.sharedMaterial)
            {
                DestroyImmediate(_material);
            }
        }
    }
}
