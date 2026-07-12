using UnityEngine;

namespace KvantWorkshop
{
    public class BallController : MonoBehaviour
    {
        [SerializeField] private float radius = 0.25f;
        [SerializeField] private float maxSpeed = 15f;
        [SerializeField] private LayerMask collisionMask = -1;

        public Vector3 Velocity { get; set; } = Vector3.forward;

        private float acceleration;
        private float baseSpeed;
        private float initialSpeed;
        private float speedMultiplier = 1f;
        private bool isAttached;

        public float Speed => baseSpeed * speedMultiplier;

        private CollisionHandler collisionHandler;
        private Transform cachedTransform;

        private void Awake()
        {
            cachedTransform = transform;
            collisionHandler = GetComponent<CollisionHandler>();
            if (collisionHandler == null)
                collisionHandler = gameObject.AddComponent<CollisionHandler>();
        }

        public void Initialize(float startSpeed, float accel)
        {
            acceleration = accel;
            baseSpeed = startSpeed;
            initialSpeed = startSpeed;
            speedMultiplier = 1f;
        }

        public void Launch(Vector3 baseDirection)
        {
            isAttached = false;
            baseSpeed = initialSpeed;
            float randomAngle = Random.Range(-30f, 30f);
            Velocity = Quaternion.Euler(0f, randomAngle, 0f) * baseDirection.normalized;
        }

        public void LaunchWithDirection(Vector3 direction)
        {
            isAttached = false;
            baseSpeed = initialSpeed;
            Velocity = direction.normalized;
        }

        public void Attach()
        {
            isAttached = true;
            Velocity = Vector3.zero;
            baseSpeed = 0f;
        }

        public void SetPosition(Vector3 position)
        {
            cachedTransform.position = position;
        }

        public void CloneAtAngle(float angleOffset)
        {
            var clone = Instantiate(gameObject, cachedTransform.position, Quaternion.identity);
            var cloneBall = clone.GetComponent<BallController>();
            if (cloneBall != null)
            {
                cloneBall.Velocity = Quaternion.Euler(0f, angleOffset, 0f) * Velocity;
                cloneBall.baseSpeed = baseSpeed;
                cloneBall.speedMultiplier = speedMultiplier;
                cloneBall.isAttached = false;
            }
        }

        public void ApplySpeedMultiplier(float multiplier)
        {
            speedMultiplier *= multiplier;
        }

        private void Update()
        {
            if (isAttached) return;

            float currentSpeed = Speed;
            float step = currentSpeed * Time.deltaTime;
            Vector3 direction = Velocity.normalized;
            int subSteps = Mathf.CeilToInt(step / radius);
            float subStep = step / Mathf.Max(subSteps, 1);

            for (int i = 0; i < subSteps; i++)
            {
                Vector3 origin = cachedTransform.position;
                if (Physics.SphereCast(origin, radius, direction, out RaycastHit hit, subStep, collisionMask, QueryTriggerInteraction.Ignore))
                {
                    Velocity = Vector3.Reflect(Velocity, hit.normal).normalized;
                    float moveDistance = hit.distance - radius;
                    if (moveDistance > 0f)
                        cachedTransform.Translate(direction * moveDistance, Space.World);
                    cachedTransform.Translate(hit.normal * 0.01f, Space.World);

                    collisionHandler.HandleCollision(hit.collider, this);
                    break;
                }
                else
                {
                    cachedTransform.Translate(direction * subStep, Space.World);
                }
            }

            Velocity = Velocity.normalized;
            baseSpeed = Mathf.Min(baseSpeed + acceleration * Time.deltaTime, maxSpeed);
        }
    }
}
