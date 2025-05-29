using UnityEngine;

public class SegmentCollider : MonoBehaviour
{
    private ElectricWire.WireControl wireControl;
    private InputManager inputManager;

    public void Init(ElectricWire.WireControl parent)
    {
        wireControl = parent;
        inputManager = FindInputManager();
    }

    private InputManager FindInputManager()
    {
        return FindObjectOfType<InputManager>();
    }

    private void Awake()
    {
        if (inputManager == null)
        {
            inputManager = FindInputManager();
        }
    }

    private void Update()
    {
        if (inputManager == null) return;

        // Use InputManager's public method to get the handler
        var handler = inputManager.GetInputHandler();
        if (handler == null) return;

        if (handler.IsRightClickPressed())
        {
            Ray ray = handler.GetPointerRay();
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider == GetComponent<Collider>())
                {
                    wireControl.OnRightClickSegment();
                }
            }
        }
    }
}
