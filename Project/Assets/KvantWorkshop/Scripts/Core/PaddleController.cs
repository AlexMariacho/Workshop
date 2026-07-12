using UnityEngine;

namespace KvantWorkshop
{
    [RequireComponent(typeof(Rigidbody))]
    public class PaddleController : MonoBehaviour
    {
        [SerializeField] private InputController _inputController;
        [SerializeField] private float _smoothSpeed = 18f;
        [SerializeField] private float _fieldHalfWidth = 4.5f;

        private Rigidbody _rigidbody;
        private float _halfWidth;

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
    }
}
