using UnityEngine;

[CreateAssetMenu(fileName = "MouseConfig", menuName = "ScriptableObject/Mouse/MouseConfig")]
public class MouseConfig : ScriptableObject
{
    [SerializeField, Range(1, 100)] private float _sensitivity;
    [SerializeField, Range(-360, 360)] private float _minRotation;
    [SerializeField, Range(90, 360)] private float _maxRotation;

    public float Sensitivity => _sensitivity;
    public float MinRotation => _minRotation;
    public float MaxRotation => _maxRotation;
}