using System.Collections;
using UnityEngine;

namespace KvantWorkshop
{
    public class PaddleController : MonoBehaviour
    {
        [SerializeField] private float speed = 8f;
        [SerializeField] private float baseWidth = 3f;
        [SerializeField] private float expandedWidth = 5f;
        [SerializeField] private Transform leftWall;
        [SerializeField] private Transform rightWall;
        [SerializeField] private Material paddleMaterial;
        [SerializeField] private GameObject ballPrefab;
        [SerializeField] private GameObject laserPrefab;
        [SerializeField] private float laserFireInterval = 0.3f;

        private BallController attachedBall;
        private bool isExpanded;
        private bool isSticky;
        private bool isLaserActive;
        private float lastLaserFireTime;
        private IInputService input;
        private GameManager gameManager;

        private void Awake()
        {
            Vector3 scale = transform.localScale;
            scale.x = baseWidth;
            transform.localScale = scale;

            if (paddleMaterial != null)
            {
                var renderer = GetComponent<MeshRenderer>();
                if (renderer != null)
                    renderer.material = paddleMaterial;
            }

            ServiceLocator.Register(this);
        }

        private void Start()
        {
            input = ServiceLocator.Get<IInputService>();
            gameManager = ServiceLocator.Get<GameManager>();

            if (gameManager != null)
            {
                gameManager.OnStateChanged += OnStateChanged;
                if (gameManager.CurrentState == GameState.AimMode)
                    SpawnAndAttachBall();
            }
        }

        private void Update()
        {
            if (input == null) return;

            float horizontal = input.GetHorizontal();
            float move = horizontal * speed * Time.deltaTime;
            float halfWidth = transform.localScale.x * 0.5f;
            Vector3 pos = transform.position;
            pos.x += move;

            if (leftWall != null && rightWall != null)
                pos.x = Mathf.Clamp(pos.x, leftWall.position.x + halfWidth, rightWall.position.x - halfWidth);

            transform.position = pos;

            if (attachedBall != null)
                attachedBall.SetPosition(GetBallAttachPoint());

            if (isLaserActive && Time.time >= lastLaserFireTime + laserFireInterval)
            {
                FireLasers();
                lastLaserFireTime = Time.time;
            }
        }

        private void OnDestroy()
        {
            ServiceLocator.Unregister<PaddleController>();
            if (gameManager != null)
                gameManager.OnStateChanged -= OnStateChanged;
        }

        private void OnStateChanged(GameState from, GameState to)
        {
            if (to == GameState.AimMode && attachedBall == null)
                SpawnAndAttachBall();

            if (from == GameState.AimMode && to == GameState.Playing && attachedBall != null)
                LaunchAttachedBall();
        }

        public void SetExpanded(bool expanded)
        {
            isExpanded = expanded;
            Vector3 scale = transform.localScale;
            scale.x = expanded ? expandedWidth : baseWidth;
            transform.localScale = scale;
        }

        public void EnableSticky()
        {
            isSticky = true;
        }

        public void EnableLaser()
        {
            isLaserActive = true;
            lastLaserFireTime = Time.time;
        }

        public void DisableLaser()
        {
            isLaserActive = false;
        }

        public bool IsSticky => isSticky;

        public float HalfWidth => transform.localScale.x * 0.5f;

        public void AttachBall(BallController ball)
        {
            attachedBall = ball;
            ball.Attach();
        }

        public Vector3 GetBallAttachPoint()
        {
            return transform.position + Vector3.forward * 0.5f;
        }

        private void SpawnAndAttachBall()
        {
            if (ballPrefab == null) return;

            var ballGo = Instantiate(ballPrefab, GetBallAttachPoint(), Quaternion.identity);
            var ball = ballGo.GetComponent<BallController>();
            if (ball == null)
                ball = ballGo.AddComponent<BallController>();

            var levelManager = ServiceLocator.Get<LevelManager>();
            if (levelManager?.CurrentLevelData != null)
            {
                var data = levelManager.CurrentLevelData;
                ball.Initialize(data.initialBallSpeed, data.ballAcceleration);
            }
            else
            {
                ball.Initialize(7f, 0.2f);
            }

            attachedBall = ball;
            ball.Attach();
        }

        private void LaunchAttachedBall()
        {
            if (attachedBall == null) return;

            var ball = attachedBall;
            attachedBall = null;
            isSticky = false;
            ball.Launch(Vector3.forward);
        }

        private void FireLasers()
        {
            if (laserPrefab == null) return;

            float halfW = HalfWidth;
            var leftPos = transform.position + Vector3.left * halfW + Vector3.forward * 0.3f;
            var rightPos = transform.position + Vector3.right * halfW + Vector3.forward * 0.3f;

            Instantiate(laserPrefab, leftPos, Quaternion.identity);
            Instantiate(laserPrefab, rightPos, Quaternion.identity);
        }

        public void StartCoroutineForEffect(PowerUpType type, float duration, System.Action onComplete)
        {
            StartCoroutine(TimedEffectRoutine(type, duration, onComplete));
        }

        private IEnumerator TimedEffectRoutine(PowerUpType type, float duration, System.Action onComplete)
        {
            yield return new WaitForSeconds(duration);
            onComplete?.Invoke();
        }
    }
}
