using UnityEngine;
using UnityEngine.EventSystems;

namespace ElectricWire
{
    public class ElectricComponentManager : MonoBehaviour
    {
        public int buildRange = 100;
        public bool continueBuildAfterPlacement = true;

        private float rotationez = 0f;
        private GameObject preview;
        private GameObject lastPrefabUse;

        private InputManager inputManager;

        public void Startup(GameObject newComponentGameObject)
        {
            lastPrefabUse = newComponentGameObject;
            preview = Instantiate(newComponentGameObject);
            preview.layer = LayerMask.NameToLayer("Ignore Raycast");
            SetChildLayers(preview.transform, LayerMask.NameToLayer("Ignore Raycast"));

            // Find InputManager automatically if not assigned
            if (inputManager == null)
                inputManager = FindInputManagerInScene();

            if (inputManager == null)
            {
                Debug.LogWarning("[ElectricComponentManager] No InputManager found on Startup!");
            }
        }

        private void OnDisable()
        {
            Destroy(preview);
        }

        private void Update()
        {
            if (preview == null)
                return;

            if (IsCancelPlacementRequested())
            {
                ElectricManager.electricManager.StopPlacement();
                return;
            }

            UpdatePreviewPositionAndRotation();

            if (IsPlaceComponentRequested())
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    // Ignore clicks on UI
                    return;
                }
                PlaceComponent();
            }
        }

        private bool IsCancelPlacementRequested()
        {
            if (inputManager == null)
            {
                Debug.LogWarning("[ElectricComponentManager] InputManager is null on IsCancelPlacementRequested");
                return false;
            }
            return inputManager.GetInputHandler().IsRightClickPressed();
        }

        private bool IsPlaceComponentRequested()
        {
            if (inputManager == null)
            {
                Debug.LogWarning("[ElectricComponentManager] InputManager is null on IsPlaceComponentRequested");
                return false;
            }
            return inputManager.GetInputHandler().IsLeftClickPressed();
        }

        private void UpdatePreviewPositionAndRotation()
        {
            RaycastHit hit;
            Ray pointerRay = inputManager?.GetInputHandler().GetPointerRay() ?? new Ray();

            bool hitDetected = Physics.Raycast(pointerRay, out hit, buildRange, Physics.DefaultRaycastLayers);

            if (hitDetected && Vector3.Distance(Camera.main.transform.position, hit.point) <= buildRange)
            {
                float mouseScrollDelta = GetScrollInput();
                if (mouseScrollDelta != 0.0f)
                    rotationez += mouseScrollDelta;

                preview.transform.position = hit.point;
                preview.transform.rotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation;
                preview.transform.Rotate(0f, rotationez * 100.0f, 0f);
            }
            else
            {
                Vector3 inFront = Camera.main.transform.position + Camera.main.transform.forward * buildRange;
                preview.transform.position = inFront;
            }
        }

        private float GetScrollInput()
        {
            // No scroll input abstraction yet, fallback to default Input system for mouse wheel
            return Input.GetAxis("Mouse ScrollWheel");
        }

        private void PlaceComponent()
        {
            var go = Instantiate(lastPrefabUse, preview.transform.position, preview.transform.rotation, ElectricManager.electricManager.allConstructionParent.transform);

            if (ElectricManager.electricManager.electricUndoRedo != null)
            {
                ElectricComponent electricComponent = go.GetComponent<ElectricComponent>();
                if (electricComponent != null && !electricComponent.skipUndoRedo)
                {
                    electricComponent.instantiatedFrom = lastPrefabUse;
                    ElectricManager.electricManager.electricUndoRedo.AddToUndoRedo(true, go, lastPrefabUse, preview.transform.position, preview.transform.rotation);
                }
            }

            Destroy(preview);
            preview = null;

            if (continueBuildAfterPlacement)
                ElectricManager.electricManager.OnClickComponentButtonUI(lastPrefabUse);
            else
                ElectricManager.electricManager.StopPlacement();
        }

        public void SetChildLayers(Transform t, int layer)
        {
            for (int i = 0; i < t.childCount; i++)
            {
                Transform child = t.GetChild(i);
                child.gameObject.layer = layer;
                SetChildLayers(child, layer);
            }
        }

        private InputManager FindInputManagerInScene()
        {
            // Prefer using InputManager if present in the scene
            return FindObjectOfType<InputManager>();
        }
    }
}
