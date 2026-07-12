using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KvantWorkshop
{
    public class PowerUpManager
    {
        private readonly GameObject powerUpPrefab;
        private readonly Transform activePowerUpsContainer;
        private int activeTimedPowerUps;
        private const int MaxActiveTimed = 2;

        public PowerUpManager(GameObject powerUpPrefab, Transform container)
        {
            this.powerUpPrefab = powerUpPrefab;
            this.activePowerUpsContainer = container;
        }

        public void SpawnPowerUp(Vector3 position, PowerUpType type)
        {
            if (IsTimedPowerUp(type) && activeTimedPowerUps >= MaxActiveTimed)
                return;

            if (powerUpPrefab == null || activePowerUpsContainer == null) return;

            Object.Instantiate(powerUpPrefab, position, Quaternion.identity, activePowerUpsContainer);

            if (IsTimedPowerUp(type))
                activeTimedPowerUps++;
        }

        public void ApplyEffect(PowerUpType type)
        {
            switch (type)
            {
                case PowerUpType.ExtraLife:
                    ServiceLocator.Get<ScoreManager>()?.AddLife();
                    break;

                case PowerUpType.ExpandPaddle:
                case PowerUpType.MultiBall:
                case PowerUpType.SpeedDown:
                case PowerUpType.Laser:
                case PowerUpType.StickyBall:
                    if (IsTimedPowerUp(type) && activeTimedPowerUps > 0)
                        activeTimedPowerUps--;
                    break;
            }
        }

        private static bool IsTimedPowerUp(PowerUpType type)
        {
            switch (type)
            {
                case PowerUpType.ExpandPaddle:
                case PowerUpType.MultiBall:
                case PowerUpType.SpeedDown:
                case PowerUpType.Laser:
                case PowerUpType.StickyBall:
                    return true;
                default:
                    return false;
            }
        }
    }
}
