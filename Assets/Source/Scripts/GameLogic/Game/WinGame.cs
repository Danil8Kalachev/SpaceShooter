using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinGame : MonoBehaviour
{
    [SerializeField] private Button _menuButton;

    private void OnEnable()
    {
        _menuButton?.onClick.AddListener(OnMenuButton);
    }

    private void OnDisable()
    {
        _menuButton?.onClick.RemoveListener(OnMenuButton);
    }

    private void OnMenuButton()
    {
        SceneManager.LoadScene(Constants.NUMBERMENUSCENE);
    }
}