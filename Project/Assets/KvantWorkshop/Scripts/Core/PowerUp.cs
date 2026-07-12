using UnityEngine;

namespace KvantWorkshop
{
    public class PowerUp : MonoBehaviour
    {
        [SerializeField] private float fallSpeed = 3f;

        public PowerUpType Type { get; private set; }

        public void Initialize(PowerUpType type)
        {
            Type = type;

            var renderer = GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                var mat = renderer.material;
                mat.color = new Color(1f, 0.8f, 0f); // #FFCC00
            }
        }

        private void Update()
        {
            transform.Translate(Vector3.back * fallSpeed * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            var paddle = other.GetComponent<PaddleController>();
            if (paddle != null)
            {
                var powerUpManager = ServiceLocator.Get<PowerUpManager>();
                powerUpManager?.ApplyEffect(Type);
                ReturnToPool();
                return;
            }

            var deathZone = other.GetComponent<DeathZone>();
            if (deathZone != null)
            {
                ReturnToPool();
            }
        }

        public void ReturnToPool()
        {
            var powerUpManager = ServiceLocator.Get<PowerUpManager>();
            powerUpManager?.ReturnPowerUp(this);
        }
    }
}
