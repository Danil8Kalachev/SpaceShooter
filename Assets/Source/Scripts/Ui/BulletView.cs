using TMPro;
using UnityEngine;

public class BulletView : MonoBehaviour
{
    [SerializeField] private Bullet _bullet;
    [SerializeField] private TextMeshProUGUI _bulletCountText;

    private void OnEnable()
    {
        _bullet.BulletCountChange += OnBulletCountChange;
    }

    private void OnDisable()
    {
        _bullet.BulletCountChange -= OnBulletCountChange;
    }

    private void Update()
    {
        OnBulletCountChange(_bullet.CountBullet);
    }

    private void OnBulletCountChange(int countBullet)
    {
        _bulletCountText.text = "Bullet: " + countBullet.ToString() + "/30";
    }
}