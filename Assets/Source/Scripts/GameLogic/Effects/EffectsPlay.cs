using UnityEngine;

public class EffectsPlay : MonoBehaviour
{
    [SerializeField] private WeaponConfig _weaponConfig;
    [SerializeField] private Transform _shootPointEffect;

    public void CreateMuzzleEffect()
    {
        var muzzle = Instantiate(_weaponConfig.MuzzlePrafab, _shootPointEffect.position, Quaternion.identity);
        muzzle.Play();
    }
}