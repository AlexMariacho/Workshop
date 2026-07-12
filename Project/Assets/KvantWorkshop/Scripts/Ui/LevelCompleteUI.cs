using UnityEngine;
using TMPro;

namespace KvantWorkshop
{
    public class LevelCompleteUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;

        private GameManager gameManager;

        private void Start()
        {
            gameManager = ServiceLocator.Get<GameManager>();
        }

        public void SetVisible(bool visible, int score)
        {
            gameObject.SetActive(visible);
            if (visible && scoreText != null)
                scoreText.text = $"SCORE: {score:D4}";
        }

        public void OnNextLevelClicked()
        {
            gameManager?.NextLevel();
        }
    }
}
