using UnityEngine;
using Zenject;

[RequireComponent (typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour, IMoveble
{
    [SerializeField] private PlayerConfig _playerConfig;

    private InputHandler _inputHandler = new InputHandler();
    private Rigidbody _rigidbody;

    [Inject]
    public void Init()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Move();
    }

    public void Move()
    {
        _inputHandler.UserInput();
        Vector3 move = transform.right * _inputHandler.MoveHorizontal + transform.forward * _inputHandler.MoveVertical;
        _rigidbody.velocity = new Vector3(move.x * _playerConfig.MoveSpeed, _rigidbody.velocity.y, move.z * _playerConfig.MoveSpeed);
    }
}