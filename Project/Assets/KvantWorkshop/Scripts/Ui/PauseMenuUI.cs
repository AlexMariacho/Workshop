using UnityEngine;

namespace KvantWorkshop
{
    public class PauseMenuUI : MonoBehaviour
    {
        private GameManager gameManager;

        private void Start()
        {
            gameManager = ServiceLocator.Get<GameManager>();
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        public void OnResumeClicked()
        {
            gameManager?.Resume();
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
