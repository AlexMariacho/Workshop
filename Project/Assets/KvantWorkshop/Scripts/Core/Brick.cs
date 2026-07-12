using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace KvantWorkshop
{
    public class Brick : MonoBehaviour
    {
        private BrickConfig config;
        private int currentHP;
        private bool indestructible;
        private Material materialInstance;
        private Color originalColor;
        private Vector3 originalPosition;

        public void Initialize(BrickConfig brickConfig)
        {
            config = brickConfig;
            currentHP = config.hp;
            indestructible = config.brickType == BrickType.Indestructible;

            var renderer = GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                materialInstance = renderer.material;
                if (config.material != null)
                    materialInstance = new Material(config.material);
                originalColor = materialInstance.color;
                materialInstance.color = config.color;
                renderer.material = materialInstance;
            }

            originalPosition = transform.position;
        }

        public void TakeDamage()
        {
            if (indestructible) return;

            currentHP--;
            StartCoroutine(FlashWhite());
            StartCoroutine(ShakeRoutine());

            if (currentHP <= 0)
            {
                DestroyBrick();
            }
        }

        private IEnumerator FlashWhite()
        {
            if (materialInstance != null)
            {
                materialInstance.color = Color.white;
                yield return new WaitForSeconds(0.05f);
                materialInstance.color = originalColor;
            }
        }

        private IEnumerator ShakeRoutine()
        {
            transform.position = originalPosition + Random.insideUnitSphere * 0.02f;
            yield return new WaitForSeconds(0.1f);
            transform.position = originalPosition;
        }

        private void DestroyBrick()
        {
            var scoreManager = ServiceLocator.Get<ScoreManager>();
            scoreManager?.AddScore(config.points);

            SpawnDestroyVFX();

            if (Random.value < config.powerUpDropChance)
            {
                var powerUpManager = ServiceLocator.Get<PowerUpManager>();
                var randomType = (PowerUpType)Random.Range(0, System.Enum.GetValues(typeof(PowerUpType)).Length);
                powerUpManager?.SpawnPowerUp(transform.position, randomType);
            }

            var levelManager = ServiceLocator.Get<LevelManager>();
            levelManager?.OnBrickDestroyed();

            Destroy(gameObject);
        }

        private void SpawnDestroyVFX()
        {
            int particleCount = Random.Range(5, 9);
            for (int i = 0; i < particleCount; i++)
            {
                var particle = GameObject.CreatePrimitive(PrimitiveType.Cube);
                particle.transform.position = transform.position;
                particle.transform.localScale = Vector3.one * 0.15f;
                var particleRenderer = particle.GetComponent<MeshRenderer>();
                if (particleRenderer != null && materialInstance != null)
                    particleRenderer.material = materialInstance;

                var rb = particle.AddComponent<Rigidbody>();
                rb.linearVelocity = Random.insideUnitSphere * 3f;
                rb.useGravity = true;

                Destroy(particle, 0.5f);
            }
        }
    }
}
