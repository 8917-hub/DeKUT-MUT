using UnityEngine;

public class SegmentCollider : MonoBehaviour
{
    private ElectricWire.WireControl wireControl;

    public void Init(ElectricWire.WireControl parent)
    {
        wireControl = parent;
    }

    private void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(1)) // Right-click
        {
            wireControl.OnRightClickSegment();
        }
    }
}
