using UnityEngine;
using UnityEngine.SceneManagement;

namespace KvantWorkshop
{
    public class MainMenuUI : MonoBehaviour
    {
        public void OnStartClicked()
        {
            SceneManager.LoadScene(1);
        }

        public void OnQuitClicked()
        {
            Application.Quit();
        }
    }
}
