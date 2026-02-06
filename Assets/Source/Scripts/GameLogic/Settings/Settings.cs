using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private Button _exitSettingsButton;

    private void Awake()
    {
        _settingsPanel.SetActive(false);
    }

    private void OnEnable()
    {
        _exitSettingsButton?.onClick.AddListener(OnHideSettingPanel);
    }

    private void OnDisable()
    {
        _exitSettingsButton?.onClick.RemoveListener(OnHideSettingPanel);
    }

    private void OnHideSettingPanel()
    {
        _settingsPanel.SetActive(false);
    }

    public void OnViseblePanel()
    {
        _settingsPanel.SetActive(true);
    }
}
