using UnityEngine;

namespace KvantWorkshop
{
    public class CollisionHandler : MonoBehaviour
    {
        public void HandleCollision(Collider collider, BallController ball)
        {
            if (collider == null || ball == null) return;

            var brick = collider.GetComponentInParent<Brick>();
            if (brick != null)
            {
                OnBallCollideBrick(ball, brick);
                return;
            }

            var wall = collider.GetComponentInParent<Wall>();
            if (wall != null)
            {
                OnBallCollideWall(ball, wall);
                return;
            }

            var paddle = collider.GetComponentInParent<PaddleController>();
            if (paddle != null)
            {
                OnBallCollidePaddle(ball, paddle);
                return;
            }
        }

        private void OnBallCollideBrick(BallController ball, Brick brick)
        {
            brick.TakeDamage();
        }

        private void OnBallCollideWall(BallController ball, Wall wall)
        {
        }

        private void OnBallCollidePaddle(BallController ball, PaddleController paddle)
        {
            float hitFactor = (ball.transform.position.x - paddle.transform.position.x) / paddle.HalfWidth;
            float angle = hitFactor * 60f;
            ball.Velocity = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;

            if (paddle.IsSticky)
            {
                paddle.AttachBall(ball);
            }
        }
    }
}
