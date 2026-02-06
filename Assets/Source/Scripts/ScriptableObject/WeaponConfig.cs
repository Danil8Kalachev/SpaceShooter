using UnityEngine;

[CreateAssetMenu(fileName = "WeaponConfig", menuName = "ScriptableObject/Weapon/WeaponConfig")]
public class WeaponConfig : ScriptableObject
{
    [Header("WeaponConfing")]
    [SerializeField, Range(1, 500)] private float _range;
    [SerializeField, Range(1, 10)] private int _damage;

    [Header("VisualWeaponConfig")]
    [SerializeField] private ParticleSystem _muzzlePrafab;

    public float Range => _range;
    public int Damage => _damage;
    public ParticleSystem MuzzlePrafab => _muzzlePrafab;
}