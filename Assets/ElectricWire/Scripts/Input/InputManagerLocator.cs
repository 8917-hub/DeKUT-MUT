// Scripts/Input/InputManagerLocator.cs
using UnityEngine;

public static class InputManagerLocator
{
    public static IInputHandler Get()
    {
        var manager = GameObject.FindFirstObjectByType<InputManager>();
        return manager != null ? manager.GetInputHandler() : null;
    }
}
