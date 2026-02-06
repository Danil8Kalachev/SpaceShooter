using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

public class Menu : MonoBehaviour
{
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _exitButton;

    [Inject] private Settings _settings;
    private int _indexLevelOneScene = 1;

    private void OnEnable()
    {
        _playButton?.onClick.AddListener(OnPlayButton);
        _settingsButton?.onClick.AddListener(OnSettingsButton);
        _exitButton?.onClick.AddListener(OnExitButton);
    }

    private void OnDisable()
    {
        _playButton?.onClick.RemoveListener(OnPlayButton);
        _settingsButton?.onClick.RemoveListener(OnExitButton);
        _exitButton?.onClick.RemoveListener(OnExitButton);
    }

    private void OnPlayButton()
    {
        SceneManager.LoadScene(_indexLevelOneScene);
    }

    [Inject]
    private void OnSettingsButton()
    {
        _settings.OnViseblePanel();
    }

    private void OnExitButton()
    {
        Application.Quit();
    }
}