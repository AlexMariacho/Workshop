using System;
using UnityEngine;

namespace KvantWorkshop
{
    public class BallController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _startSpeed = 6.5f;
        [SerializeField] private float _maxSpeed = 9.5f;
        [SerializeField] private float _speedIncrease = 0.05f;
        [SerializeField] private float _maxPaddleAngleDeg = 65f;
        [SerializeField] private float _minVerticalComponent = 0.25f;

        public event Action OnDeathZoneHit;

        private Rigidbody _rigidbody;
        private Transform _paddleTransform;
        private bool _isAttached = true;
        private float _currentSpeed;
        private bool _deathReported;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.useGravity = false;
            _rigidbody.constraints = RigidbodyConstraints.FreezePositionZ
                                  | RigidbodyConstraints.FreezeRotation;
            _rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            _currentSpeed = _startSpeed;
            _deathReported = false;
        }

        public void AttachToPaddle(Transform paddle)
        {
            _paddleTransform = paddle;
            _isAttached = true;
            _deathReported = false;

            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;

            if (_paddleTransform != null)
            {
                transform.position = new Vector3(
                    _paddleTransform.position.x,
                    transform.position.y,
                    0f
                );
            }
        }

        public void Launch()
        {
            if (!_isAttached || _paddleTransform == null)
                return;

            _isAttached = false;
            transform.SetParent(null);

            var randomX = UnityEngine.Random.Range(-0.7f, 0.7f);
            var direction = new Vector3(randomX, 1f, 0f).normalized;

            _rigidbody.linearVelocity = direction * _currentSpeed;
        }

        private void Update()
        {
            if (_isAttached && _paddleTransform != null)
            {
                transform.position = new Vector3(
                    _paddleTransform.position.x,
                    transform.position.y,
                    0f
                );
            }
        }

        private void FixedUpdate()
        {
            if (_isAttached)
                return;

            var velocity = _rigidbody.linearVelocity;
            var speed = velocity.magnitude;

            if (speed < 0.01f)
            {
                velocity = Vector3.up * _currentSpeed;
                _rigidbody.linearVelocity = velocity;
                return;
            }

            var normalized = velocity / speed;
            AdjustVerticalComponent(ref normalized);

            _currentSpeed = Mathf.Min(_currentSpeed + _speedIncrease * Time.fixedDeltaTime, _maxSpeed);
            _rigidbody.linearVelocity = normalized * _currentSpeed;
        }

        private void AdjustVerticalComponent(ref Vector3 direction)
        {
            if (Mathf.Abs(direction.y) < _minVerticalComponent)
            {
                direction.y = direction.y >= 0f
                    ? _minVerticalComponent
                    : -_minVerticalComponent;

                var xComponent = Mathf.Sqrt(1f - direction.y * direction.y);
                direction.x = Mathf.Sign(direction.x) * xComponent;
                direction.Normalize();
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_isAttached)
                return;

            if (collision.gameObject.CompareTag("Paddle"))
            {
                HandlePaddleBounce(collision);
                return;
            }

            if (collision.gameObject.CompareTag("Wall"))
            {
                return;
            }

            var brick = collision.gameObject.GetComponent<Brick>();
            if (brick != null)
            {
                brick.ApplyDamage();
                return;
            }
        }

        private void HandlePaddleBounce(Collision collision)
        {
            var paddle = collision.gameObject.GetComponent<PaddleController>();
            if (paddle != null)
                paddle.PlayHitFeedback();

            var contactPoint = collision.GetContact(0).point;
            var paddleCenter = collision.transform.position;

            var offsetX = contactPoint.x - paddleCenter.x;
            var maxOffset = collision.collider.bounds.extents.x + GetComponent<SphereCollider>().radius;
            var normalizedOffset = Mathf.Clamp(offsetX / maxOffset, -1f, 1f);

            var angleRad = normalizedOffset * _maxPaddleAngleDeg * Mathf.Deg2Rad;
            var direction = new Vector3(Mathf.Sin(angleRad), Mathf.Cos(angleRad), 0f).normalized;

            _rigidbody.linearVelocity = direction * _currentSpeed;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_isAttached)
                return;

            if (other.CompareTag("DeathZone"))
            {
                ReportDeath();
            }
        }

        private void ReportDeath()
        {
            if (_deathReported)
                return;

            _deathReported = true;
            OnDeathZoneHit?.Invoke();
        }

        private void OnDestroy()
        {
            OnDeathZoneHit = null;
        }
    }
}
