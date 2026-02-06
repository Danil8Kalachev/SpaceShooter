using TMPro;
using UnityEngine;

public class HealthView : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private TextMeshProUGUI _healthText;

    private void OnEnable()
    {
        _player.OnHealthChange += HealthChange;
    }

    private void OnDisable()
    {
        _player.OnHealthChange -= HealthChange;
    }

    private void HealthChange(int health)
    {
        _healthText.text = "Health: " + health.ToString() + "/5";
    }
}