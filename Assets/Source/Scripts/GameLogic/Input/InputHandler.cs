using UnityEngine;

public class InputHandler
{
    private float _moveHorizontal;
    private float _moveVertical;
    private float _mouseX;
    private float _mouseY;

    public float MoveHorizontal => _moveHorizontal;
    public float MoveVertical => _moveVertical;
    public float MouseX => _mouseX;
    public float MouseY => _mouseY;

    public void UserInput()
    {
        _moveHorizontal = Input.GetAxis(Constants.HORIZONTAL);
        _moveVertical = Input.GetAxis(Constants.VERTICAL);
    }

    public void MouseInput()
    {
        _mouseX = Input.GetAxis(Constants.MOUSEX);
        _mouseY = Input.GetAxis(Constants.MOUSEY);
    }
}