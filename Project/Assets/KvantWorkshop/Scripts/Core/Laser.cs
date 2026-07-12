using UnityEngine;

namespace KvantWorkshop
{
    public class Laser : MonoBehaviour
    {
        [SerializeField] private float speed = 20f;
        [SerializeField] private LayerMask brickMask = -1;

        private float damageInterval = 0.1f;
        private float lastDamageTime;

        private void Update()
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.World);

            if (Time.time >= lastDamageTime + damageInterval)
            {
                CheckBrickCollision();
                lastDamageTime = Time.time;
            }

            if (transform.position.z > 10f)
                Destroy(gameObject);
        }

        private void CheckBrickCollision()
        {
            var colliders = Physics.OverlapSphere(transform.position, 0.2f, brickMask);
            foreach (var col in colliders)
            {
                var brick = col.GetComponentInParent<Brick>();
                if (brick != null)
                {
                    brick.TakeDamage();
                    Destroy(gameObject);
                    return;
                }
            }
        }
    }
}
