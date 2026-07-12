using System.Collections;
using UnityEngine;

namespace KvantWorkshop
{
    [RequireComponent(typeof(Rigidbody))]
    public class PaddleController : MonoBehaviour
    {
        [SerializeField] private InputController _inputController;
        [SerializeField] private float _smoothSpeed = 18f;
        [SerializeField] private float _fieldHalfWidth = 4.5f;
        [SerializeField] private float _hitFeedbackDuration = 0.12f;
        [SerializeField] private float _hitSquashY = 0.7f;
        [SerializeField] private float _hitStretchX = 1.2f;

        private Rigidbody _rigidbody;
        private float _halfWidth;
        private Vector3 _originalScale;
        private Coroutine _hitRoutine;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.useGravity = false;
            _rigidbody.constraints = RigidbodyConstraints.FreezePositionY
                                   | RigidbodyConstraints.FreezePositionZ
                                   | RigidbodyConstraints.FreezeRotation;

            var boxCollider = GetComponent<BoxCollider>();
            if (boxCollider != null)
                _halfWidth = boxCollider.size.x * transform.localScale.x * 0.5f;

            _originalScale = transform.localScale;
        }

        private void OnValidate()
        {
            if (_inputController == null)
                Debug.LogError($"[PaddleController] InputController reference is missing on '{gameObject.name}'.", this);
        }

        private void FixedUpdate()
        {
            if (_inputController == null)
                return;

            var targetX = _inputController.TargetWorldPosition.x;
            var minX = -_fieldHalfWidth + _halfWidth;
            var maxX = _fieldHalfWidth - _halfWidth;
            targetX = Mathf.Clamp(targetX, minX, maxX);

            var currentX = _rigidbody.position.x;
            var newX = Mathf.Lerp(currentX, targetX, _smoothSpeed * Time.fixedDeltaTime);

            _rigidbody.MovePosition(new Vector3(newX, _rigidbody.position.y, 0f));
        }

        public void PlayHitFeedback()
        {
            if (_hitRoutine != null)
                StopCoroutine(_hitRoutine);
            _hitRoutine = StartCoroutine(HitRoutine());
        }

        private IEnumerator HitRoutine()
        {
            var squashed = new Vector3(_originalScale.x * _hitStretchX, _originalScale.y * _hitSquashY, _originalScale.z);
            transform.localScale = squashed;

            var elapsed = 0f;
            while (elapsed < _hitFeedbackDuration)
            {
                elapsed += Time.deltaTime;
                var t = elapsed / _hitFeedbackDuration;
                transform.localScale = Vector3.Lerp(squashed, _originalScale, t);
                yield return null;
            }

            transform.localScale = _originalScale;
            _hitRoutine = null;
        }
    }
}
