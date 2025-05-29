// Scripts/Input/InputManager.cs
using UnityEngine;
using UnityEngine.XR;
#if UNITY_XR_INTERACTION_TOOLKIT
using UnityEngine.XR.Interaction.Toolkit;
#endif
using System.Collections.Generic;

public class InputManager : MonoBehaviour
{
    private enum InputMode { Desktop, VR }

    private InputMode inputMode;
    private IInputHandler inputHandler;

    [Header("VR Setup")]
    #if UNITY_XR_INTERACTION_TOOLKIT
        public XRController vrController;
    #else
        public Object vrController; // Placeholder if XR Interaction Toolkit is not present
    #endif
    public Transform vrPointerOrigin;

    [Header("Desktop Setup")]
    public Transform cameraTransform;

    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float lookSensitivity = 2f;
    private float rotationX = 0f;

    void Start()
    {
        DetectInputMode();

        if (inputMode == InputMode.VR)
        {
            Debug.Log("Using VR input mode");
            inputHandler = new VRInputHandler(vrController, vrPointerOrigin);
        }
        else
        {
            Debug.Log("Using Desktop input mode");
            inputHandler = new DesktopInputHandler();

            if (cameraTransform == null)
                cameraTransform = Camera.main?.transform;
        }
    }

    void Update()
    {
        HandleMovement();
        HandleClickRaycast();
    }

    void HandleMovement()
    {
        Vector2 move = inputHandler.GetMovement();
        Vector3 direction = new Vector3(move.x, 0, move.y);
        transform.Translate(direction * moveSpeed * Time.deltaTime, Space.Self);
    }

    void HandleClickRaycast()
    {
        if (inputHandler.IsLeftClickPressed())
        {
            Ray ray = inputHandler.GetPointerRay();
            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                Debug.Log($"Selected: {hit.collider.name}");
            }
        }

        if (inputHandler.IsRightClickPressed())
        {
            Debug.Log("Right Click / Grip Pressed!");
        }
    }

    private void DetectInputMode()
    {
        List<XRInputSubsystem> subsystems = new List<XRInputSubsystem>();
        SubsystemManager.GetSubsystems(subsystems);

        foreach (var subsystem in subsystems)
        {
            if (subsystem.running)
            {
                inputMode = InputMode.VR;
                return;
            }
        }

        inputMode = InputMode.Desktop;
    }

    public IInputHandler GetInputHandler() => inputHandler;

}
