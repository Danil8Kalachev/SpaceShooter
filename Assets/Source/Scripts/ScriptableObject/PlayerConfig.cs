using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfig", menuName = "ScriptableObject/Player/PlayerConfig")]
public class PlayerConfig : ScriptableObject
{
    [SerializeField, Range(1, 10)] private float _moveSpeed;

    public float MoveSpeed => _moveSpeed;
}