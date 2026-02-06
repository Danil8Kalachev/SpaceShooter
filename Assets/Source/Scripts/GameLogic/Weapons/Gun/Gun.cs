using UnityEngine;
using Zenject;

public class Gun : Weapon
{
    [SerializeField] private WeaponConfig _weaponConfig;
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private Bullet _bullet;

    private WeaponRecoil _weaponRecoil;

    [Inject]
    public void Init(WeaponRecoil weaponRecoil)
    {
        _weaponRecoil = weaponRecoil;
    }

    public override void Shoot()
    {
        _weaponRecoil.ApplyRecoil();
        RaycastHit hit;
        if (Physics.Raycast(_mainCamera.transform.position,
            _mainCamera.transform.forward, out hit, _weaponConfig.Range))
        {
            _bullet.UseBullet();

            Robot robot = hit.transform.GetComponent<Robot>();

            if (robot != null)
                robot.TakeDamage(_weaponConfig.Damage);
        }
    }
}