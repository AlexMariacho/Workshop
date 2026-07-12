using UnityEngine;
using TMPro;

namespace KvantWorkshop
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI finalScoreText;

        private GameManager gameManager;

        private void Start()
        {
            gameManager = ServiceLocator.Get<GameManager>();
        }

        public void SetVisible(bool visible, int finalScore)
        {
            gameObject.SetActive(visible);
            if (visible && finalScoreText != null)
                finalScoreText.text = $"FINAL SCORE: {finalScore:D4}";
        }

        public void OnRestartClicked()
        {
            gameManager?.Restart();
        }

        public void OnMainMenuClicked()
        {
            gameManager?.ReturnToMenu();
        }
    }
}
