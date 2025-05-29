// Scripts/Input/VRInputHandler.cs
using UnityEngine;
#if UNITY_XR_INTERACTION_TOOLKIT
using UnityEngine.XR.Interaction.Toolkit;
#endif
public class VRInputHandler : IInputHandler
{

#if UNITY_XR_INTERACTION_TOOLKIT
    private XRController controller;         // Usually Right Controller
#else
    private object controller; // Fallback to object if XRController is not available
#endif
    private Transform pointerOrigin;         // Where the ray comes from

#if UNITY_XR_INTERACTION_TOOLKIT
    public VRInputHandler(XRController controller, Transform pointerOrigin)
    {
        this.controller = controller;
        this.pointerOrigin = pointerOrigin;
    }

    public Vector2 GetMovement()
    {
        if (controller.inputDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 input))
        {
            return input;
        }
        return Vector2.zero;
    }

    public Vector2 GetLook()
    {
        // VR doesn't use mouse look; return zero.
        return Vector2.zero;
    }

    public bool IsLeftClickPressed()
    {
        // Simulate "left click" with trigger button
        controller.inputDevice.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed);
        return pressed;
    }

    public bool IsRightClickPressed()
    {
        // Simulate "right click" with grip button
        controller.inputDevice.TryGetFeatureValue(CommonUsages.gripButton, out bool pressed);
        return pressed;
    }

    public Ray GetPointerRay()
    {
        return new Ray(pointerOrigin.position, pointerOrigin.forward);
    }
#else
    public VRInputHandler(object controller, Transform pointerOrigin)
    {
        this.controller = controller;
        this.pointerOrigin = pointerOrigin;
    }

    public Vector2 GetMovement()
    {
        // XR not available
        return Vector2.zero;
    }

    public Vector2 GetLook()
    {
        // VR doesn't use mouse look; return zero.
        return Vector2.zero;
    }

    public bool IsLeftClickPressed()
    {
        // XR not available
        return false;
    }

    public bool IsRightClickPressed()
    {
        // XR not available
        return false;
    }

    public Ray GetPointerRay()
    {
        return new Ray(pointerOrigin.position, pointerOrigin.forward);
    }
#endif
}
