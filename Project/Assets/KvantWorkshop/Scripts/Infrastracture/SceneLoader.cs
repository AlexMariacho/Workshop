using UnityEngine;
using UnityEngine.SceneManagement;

namespace KvantWorkshop
{
    public class SceneLoader : MonoBehaviour
    {
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public void LoadScene(int buildIndex)
        {
            SceneManager.LoadScene(buildIndex);
        }

        public void LoadMainMenu()
        {
            LoadScene(0);
        }

        public void LoadGameScene()
        {
            LoadScene(1);
        }
    }
}
