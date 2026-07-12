using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KvantWorkshop
{
    public class PowerUpManager
    {
        private readonly GameObject powerUpPrefab;
        private readonly Transform activePowerUpsContainer;
        private readonly ObjectPool<PowerUp> pool;
        private readonly List<(PowerUpType type, float endTime)> activeTimedEffects = new List<(PowerUpType, float)>();
        private const int MaxActiveTimed = 2;
        private const float ExpandDuration = 15f;
        private const float SpeedDownDuration = 10f;
        private const float LaserDuration = 10f;

        public PowerUpManager(GameObject powerUpPrefab, Transform container)
        {
            this.powerUpPrefab = powerUpPrefab;
            this.activePowerUpsContainer = container;

            if (powerUpPrefab != null)
            {
                var poolRoot = new GameObject("PowerUpPool").transform;
                poolRoot.SetParent(container);
                var template = Object.Instantiate(powerUpPrefab).GetComponent<PowerUp>();
                if (template == null)
                    template = powerUpPrefab.AddComponent<PowerUp>();
                template.gameObject.SetActive(false);
                pool = new ObjectPool<PowerUp>(template, poolRoot, 10);
            }
        }

        public void SpawnPowerUp(Vector3 position, PowerUpType type)
        {
            if (IsTimedEffect(type) && activeTimedEffects.Count >= MaxActiveTimed)
                return;

            if (pool == null) return;

            var powerUp = pool.Get();
            powerUp.transform.position = position;
            powerUp.transform.rotation = Quaternion.identity;
            powerUp.Initialize(type);
        }

        public void ReturnPowerUp(PowerUp powerUp)
        {
            if (powerUp != null)
                pool.Return(powerUp);
        }

        public void ApplyEffect(PowerUpType type)
        {
            switch (type)
            {
                case PowerUpType.ExtraLife:
                    ServiceLocator.Get<ScoreManager>()?.AddLife();
                    break;

                case PowerUpType.ExpandPaddle:
                    ApplyTimedEffect(type, ExpandDuration,
                        () => ServiceLocator.Get<PaddleController>()?.SetExpanded(true),
                        () => ServiceLocator.Get<PaddleController>()?.SetExpanded(false));
                    break;

                case PowerUpType.MultiBall:
                    ApplyMultiBall();
                    break;

                case PowerUpType.SpeedDown:
                    ApplySpeedDown();
                    break;

                case PowerUpType.Laser:
                    ApplyTimedEffect(type, LaserDuration,
                        () => ServiceLocator.Get<PaddleController>()?.EnableLaser(),
                        () => ServiceLocator.Get<PaddleController>()?.DisableLaser());
                    break;

                case PowerUpType.StickyBall:
                    ServiceLocator.Get<PaddleController>()?.EnableSticky();
                    break;
            }
        }

        private void ApplyTimedEffect(PowerUpType type, float duration, Action apply, Action revert)
        {
            if (activeTimedEffects.Count >= MaxActiveTimed)
                activeTimedEffects.RemoveAt(0);

            activeTimedEffects.Add((type, Time.time + duration));
            apply?.Invoke();

            var runner = GetCoroutineRunner();
            if (runner != null)
                runner.StartCoroutineForEffect(type, duration, revert);
        }

        private void ApplyMultiBall()
        {
            var balls = Object.FindObjectsOfType<BallController>();
            if (balls.Length == 0) return;

            var referenceBall = balls[0];
            referenceBall.CloneAtAngle(-15f);
            referenceBall.CloneAtAngle(15f);
        }

        private void ApplySpeedDown()
        {
            if (activeTimedEffects.Count >= MaxActiveTimed)
                activeTimedEffects.RemoveAt(0);

            activeTimedEffects.Add((PowerUpType.SpeedDown, Time.time + SpeedDownDuration));

            var balls = Object.FindObjectsOfType<BallController>();
            foreach (var ball in balls)
                ball.ApplySpeedMultiplier(0.7f);

            var runner = GetCoroutineRunner();
            if (runner != null)
            {
                runner.StartCoroutineForEffect(PowerUpType.SpeedDown, SpeedDownDuration, () =>
                {
                    var activeBalls = Object.FindObjectsOfType<BallController>();
                    foreach (var ball in activeBalls)
                        ball.ApplySpeedMultiplier(1f / 0.7f);
                });
            }
        }

        private static bool IsTimedEffect(PowerUpType type)
        {
            switch (type)
            {
                case PowerUpType.ExpandPaddle:
                case PowerUpType.SpeedDown:
                case PowerUpType.Laser:
                case PowerUpType.StickyBall:
                    return true;
                default:
                    return false;
            }
        }

        private static PaddleController GetCoroutineRunner()
        {
            return ServiceLocator.Get<PaddleController>();
        }
    }
}
