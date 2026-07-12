using UnityEngine;

namespace KvantWorkshop
{
    public class DebugHud : MonoBehaviour
    {
        [SerializeField] private GameController _gameController;

        private int _score;
        private int _lives;
        private int _level;
        private GameState _state;

        private void OnEnable()
        {
            if (_gameController == null)
                return;

            _gameController.OnScoreChanged += HandleScoreChanged;
            _gameController.OnLivesChanged += HandleLivesChanged;
            _gameController.OnLevelChanged += HandleLevelChanged;
            _gameController.OnStateChanged += HandleStateChanged;

            _score = _gameController.Score;
            _lives = _gameController.Lives;
            _level = _gameController.CurrentLevel;
            _state = _gameController.State;
        }

        private void OnDisable()
        {
            if (_gameController == null)
                return;

            _gameController.OnScoreChanged -= HandleScoreChanged;
            _gameController.OnLivesChanged -= HandleLivesChanged;
            _gameController.OnLevelChanged -= HandleLevelChanged;
            _gameController.OnStateChanged -= HandleStateChanged;
        }

        private void HandleScoreChanged(int value) => _score = value;
        private void HandleLivesChanged(int value) => _lives = value;
        private void HandleLevelChanged(int value) => _level = value;
        private void HandleStateChanged(GameState state) => _state = state;

        private void OnGUI()
        {
            var style = new GUIStyle(GUI.skin.label);
            style.fontSize = 28;
            style.normal.textColor = Color.white;

            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            GUILayout.Label($"Score: {_score}", style);
            GUILayout.Label($"Lives: {_lives}", style);
            GUILayout.Label($"Level: {_level}/3", style);
            GUILayout.Label($"State: {_state}", style);
            GUILayout.EndArea();

            if (_state == GameState.Start)
            {
                var centerStyle = new GUIStyle(GUI.skin.label);
                centerStyle.fontSize = 32;
                centerStyle.normal.textColor = Color.white;
                centerStyle.alignment = TextAnchor.MiddleCenter;

                GUI.Label(new Rect(0, Screen.height * 0.35f, Screen.width, 60),
                    "ARKANOID", centerStyle);

                var hintStyle = new GUIStyle(GUI.skin.label);
                hintStyle.fontSize = 20;
                hintStyle.normal.textColor = Color.gray;
                hintStyle.alignment = TextAnchor.MiddleCenter;

                GUI.Label(new Rect(0, Screen.height * 0.5f, Screen.width, 40),
                    "Press ENTER or SPACE to start", hintStyle);
            }

            if (_state == GameState.Ready)
            {
                var hintStyle = new GUIStyle(GUI.skin.label);
                hintStyle.fontSize = 20;
                hintStyle.normal.textColor = Color.white;
                hintStyle.alignment = TextAnchor.MiddleCenter;

                GUI.Label(new Rect(0, Screen.height * 0.6f, Screen.width, 40),
                    "TAP OR PRESS SPACE TO LAUNCH", hintStyle);
            }
        }
    }
}
