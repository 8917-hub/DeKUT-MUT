// Scripts/Input/RayInteractionHandler.cs
using UnityEngine;

namespace ElectricWire
{
    public class RayInteractionHandler : MonoBehaviour
    {
        private IInputHandler inputHandler;

        private void Start()
        {
            inputHandler = InputManagerLocator.Get(); // helper method to get the current input handler
        }

        void Update()
        {
            if (inputHandler == null) return;

            // Replace this with your interaction logic
            if (inputHandler.IsLeftClickPressed())
            {
                Ray ray = inputHandler.GetPointerRay();
                if (Physics.Raycast(ray, out RaycastHit hit, 100f))
                {
                    // Call ElectricManager or other system with this
                    Debug.Log("Clicked: " + hit.collider.name);

                    // var placementManager = hit.collider.GetComponent<IPlacable>();
                    // placementManager?.OnClick();
                }
            }
        }
    }
}
