using UnityEngine;
using UnityEngine.UI;

public class GameMenuController : MonoBehaviour
{
    [SerializeField] private Button _menuButton;
    [SerializeField] private GameObject _menuPanel;

    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _authorsButton;
    [SerializeField] private Button _backButton;

    private void Awake()
    {
        _menuButton.onClick.AddListener(OpenMenu);
        _backButton.onClick.AddListener(CloseMenu);

        _menuPanel.SetActive(false);
    }

    private void OpenMenu()
    {
        _menuPanel.SetActive(true);
    }

    private void CloseMenu()
    {
        _menuPanel.SetActive(false);
    }
}
