// Scripts/Input/DesktopInputHandler.cs
using UnityEngine;

public class DesktopInputHandler : IInputHandler
{
    public Vector2 GetMovement()
    {
        float horizontal = Input.GetAxis("Horizontal"); // A/D or Left/Right
        float vertical = Input.GetAxis("Vertical");     // W/S or Up/Down
        return new Vector2(horizontal, vertical);
    }

    public Vector2 GetLook()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        return new Vector2(mouseX, mouseY);
    }

    public bool IsLeftClickPressed()
    {
        return Input.GetMouseButtonDown(0);
    }

    public bool IsRightClickPressed()
    {
        return Input.GetMouseButtonDown(1);
    }

    public Ray GetPointerRay()
    {
        return Camera.main.ScreenPointToRay(Input.mousePosition);
    }
}
