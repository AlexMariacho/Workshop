using UnityEngine;

namespace KvantWorkshop
{
    public class DeathZone : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            var ball = other.GetComponent<BallController>();
            if (ball != null)
            {
                Destroy(ball.gameObject);
                var gm = ServiceLocator.Get<GameManager>();
                gm?.OnBallLost();
                return;
            }

            var powerUp = other.GetComponent<PowerUp>();
            if (powerUp != null)
            {
                powerUp.ReturnToPool();
            }
        }
    }
}
