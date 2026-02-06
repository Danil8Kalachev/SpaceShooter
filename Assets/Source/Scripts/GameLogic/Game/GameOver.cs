using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _menuButton;

    private void OnEnable()
    {
        _restartButton.onClick.AddListener(OnRestartButton);
        _menuButton.onClick.AddListener(OnMenuButton);
    }

    private void OnDisable()
    {
        _restartButton.onClick.RemoveListener(OnRestartButton);
        _menuButton.onClick.RemoveListener(OnMenuButton);
    }

    private void OnRestartButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    private void OnMenuButton()
    {
        SceneManager.LoadScene(Constants.NUMBERMENUSCENE);
    }
}