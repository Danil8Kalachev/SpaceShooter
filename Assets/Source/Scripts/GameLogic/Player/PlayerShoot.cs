using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private Gun _gun;
    [SerializeField] private Bullet _bullet;
    [SerializeField] private AudioSource _gunShootSound;
    [SerializeField] private EffectsPlay _effectsPlay;

    private AudioPlay _audioPlay = new AudioPlay();

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && _bullet.CountBullet > 0)
        {
            _gun.Shoot();
            _audioPlay.PlaySound(_gunShootSound);
            _effectsPlay.CreateMuzzleEffect();
        }
    }
}