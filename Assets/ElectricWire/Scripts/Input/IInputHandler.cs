// Scripts/Input/IInputHandler.cs
using UnityEngine;

public interface IInputHandler
{
    Vector2 GetMovement();           // WASD input
    Vector2 GetLook();               // Mouse look input
    bool IsLeftClickPressed();       // Left click
    bool IsRightClickPressed();      // Right click
    Ray GetPointerRay();             // For raycasting
}
