using System;
using System.Collections;
using UnityEngine;
using Zenject;

public class Bullet : MonoBehaviour
{
    [SerializeField, Range(1, 30)] private int _maxCountBullet;

    private int _countBullet;

    public int CountBullet => _countBullet;

    public event Action<int> BulletCountChange;

    [Inject]
    public void Init()
    {
        _countBullet = _maxCountBullet;
    }

    public void UseBullet()
    {
        if (_countBullet > 0)
        {
            _countBullet--;
            BulletCountChange?.Invoke(_countBullet);
        }

        if (_countBullet <= 0)
        {
            StartCoroutine(ReloadBullet());
        }
    }

    public IEnumerator ReloadBullet()
    {
        yield return new WaitForSeconds(5);
        _countBullet = _maxCountBullet;
    }
}