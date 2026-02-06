using UnityEngine;
using Zenject;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private MouseConfig _mouseConfig;

    private InputHandler _inputHandler = new InputHandler();

    private float _rotationX;
    private float _rotationY;

    private void Update()
    {
        Look();
    }

    private void Look()
    {
        _inputHandler.MouseInput();

        _rotationX += _inputHandler.MouseX * _mouseConfig.Sensitivity;
        _rotationY += _inputHandler.MouseY * _mouseConfig.Sensitivity;

        _rotationX = Mathf.Clamp(_rotationX, _mouseConfig.MinRotation, _mouseConfig.MaxRotation);
        _rotationY = Mathf.Clamp(_rotationY, _mouseConfig.MinRotation, _mouseConfig.MaxRotation);

        transform.eulerAngles = new Vector3(-_rotationY, _rotationX, 0);
    }
}
