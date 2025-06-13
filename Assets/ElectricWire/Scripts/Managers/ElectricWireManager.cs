using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ElectricWire
{
    public class ElectricWireManager : MonoBehaviour
    {
        public bool makeConnectorGlow = true;
        public float connectMaxRange = 10;
        public float wireMaxRange = 100;
        public float wireMaxSegment = 100;
        public bool continueWireAfterPlacement = true;

        private Color canBuildColor = Color.cyan;
        private Color cantBuildColor = Color.red;
        private int buildRange = 100;

        [Header("Wire Prefabs")]
        [SerializeField] private GameObject liveWirePrefab;
        [SerializeField] private GameObject neutralWirePrefab;

        [SerializeField] private CircuitManager circuitManager;
        [SerializeField] private InputManager inputManager;

        private bool isPlacingWire = false;
        private int numberOfSegment = 0;
        private Transform targetOne;
        private bool targetOneIsInput = false;
        private Transform targetTwo;
        private List<Vector3> wireSegments = new List<Vector3>();
        private Vector3 targetSegment;
        private GameObject preview;
        private int actualSegmentPosition = 1;

        // Allows runtime assignment from external scripts without breaking compatibility
        public void Startup(GameObject newWireGameObject)
        {
            if (newWireGameObject == null)
            {
                Debug.LogWarning("[ElectricWireManager] Startup called with null GameObject.");
                return;
            }

            // Heuristic: assign based on tag or name
            string lowerName = newWireGameObject.name.ToLower();

            if (lowerName.Contains("neutral"))
            {
                neutralWirePrefab = newWireGameObject;
                Debug.Log("[ElectricWireManager] Neutral wire prefab set via Startup().");
            }
            else if (lowerName.Contains("live"))
            {
                liveWirePrefab = newWireGameObject;
                Debug.Log("[ElectricWireManager] Live wire prefab set via Startup().");
            }
            else
            {
                // If unknown, default to liveWirePrefab
                liveWirePrefab = newWireGameObject;
                Debug.LogWarning("[ElectricWireManager] Could not determine wire type from name. Defaulting to live wire.");
            }
        }

        private void Awake()
        {
            if (inputManager == null)
            {
                Debug.LogWarning("[ElectricWireManager] InputManager not assigned!");
                return;
            }
        }

        private void Update()
        {
            if (inputManager == null)
            {
                Debug.LogWarning("[ElectricWireManager] No InputManager assigned! Please assign it via inspector.");
                return;
            }

            var inputHandler = inputManager.GetInputHandler();
            if (inputHandler == null)
            {
                Debug.LogWarning("[ElectricWireManager] InputHandler not available from InputManager.");
                return;
            }

            RaycastHit hit;
            Ray ray = inputHandler.GetPointerRay();

            bool hasHit = Physics.Raycast(ray, out hit, buildRange, Physics.DefaultRaycastLayers);

            if (hasHit && makeConnectorGlow)
            {
                WireConnector wireConnector = hit.transform.GetComponent<WireConnector>();
                if (wireConnector != null)
                    wireConnector.EnableGlow();
            }

            if (preview != null)
            {
                if (inputHandler.IsRightClickPressed())
                {
                    isPlacingWire = false;
                    Destroy(preview);
                    return;
                }

                if (hasHit && Vector3.Distance(Camera.main.transform.position, hit.point) <= buildRange)
                {
                    preview.GetComponent<LineRenderer>().SetPosition(actualSegmentPosition, hit.point);
                }
                else
                {
                    Vector3 inFront = Camera.main.transform.position + Camera.main.transform.forward * buildRange;
                    preview.GetComponent<LineRenderer>().SetPosition(actualSegmentPosition, inFront);
                }

                bool canBuild = CanBuildThere(hit);
                foreach (Renderer renderer in preview.GetComponentsInChildren<Renderer>())
                {
                    renderer.material.color = canBuild ? canBuildColor : cantBuildColor;
                }
            }

            if (inputHandler.IsLeftClickPressed())
            {
                if (EventSystem.current.IsPointerOverGameObject())
                    return;

                if (!hasHit)
                    return;

                if (CanBuildThere(hit))
                    PlaceWire();

                GameObject wirePrefabToUse = targetOneIsInput ? liveWirePrefab : neutralWirePrefab;


                GameObject go = Instantiate(wirePrefabToUse);
                go.GetComponent<WireControl>().SetupLine(wireSegments);

                if (circuitManager != null)
                    go.transform.SetParent(circuitManager.transform);
                else if (ElectricManager.electricManager != null)
                    go.transform.SetParent(ElectricManager.electricManager.allConstructionParent.transform);
                else
                    Debug.LogWarning("[ElectricWireManager] No ElectricManager found for parenting.");

                if (circuitManager != null)
                    circuitManager.CheckCircuitState();
                else
                    Debug.LogWarning("[ElectricWireManager] CircuitManager reference is missing!");

                return;
            }

            if (inputHandler.IsRightClickPressed())
            {
                Destroy(preview);
                if (ElectricManager.electricManager != null)
                    ElectricManager.electricManager.StopPlacement();
                else
                    Debug.LogWarning("[ElectricWireManager] No ElectricManager found to stop placement.");

                return;
            }
        }

        private void PlaceWire()
        {
            if (!isPlacingWire)
            {
                isPlacingWire = true;
                numberOfSegment = 0;
                targetTwo = null;
                wireSegments.Clear();
                wireSegments.Add(targetOne.position);

                preview = new GameObject("WirePreview");
                preview.transform.position = targetOne.position;

                var lineRenderer = preview.AddComponent<LineRenderer>();
                lineRenderer.useWorldSpace = true;
                lineRenderer.startWidth = 0.05f;
                lineRenderer.endWidth = 0.05f;
                lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, targetOne.position);
                lineRenderer.SetPosition(1, targetOne.position);

                actualSegmentPosition = 1;
                return;
            }

            if (targetTwo != null)
            {
                isPlacingWire = false;
                wireSegments.Add(targetTwo.position);
                Destroy(preview);

                GameObject wirePrefabToUse = targetOneIsInput ? liveWirePrefab : neutralWirePrefab;


                GameObject newWire = Instantiate(wirePrefabToUse);
                WireControl wireControl = newWire.GetComponent<WireControl>();
                wireControl.SetupLine(wireSegments);

                if (circuitManager != null)
                    newWire.transform.SetParent(circuitManager.transform);
                else if (ElectricManager.electricManager != null)
                    newWire.transform.SetParent(ElectricManager.electricManager.allConstructionParent.transform);
                else
                    Debug.LogWarning("[ElectricWireManager] No ElectricManager found for parenting.");

                if (ElectricManager.electricManager != null && ElectricManager.electricManager.electricUndoRedo != null && !wireControl.skipUndoRedo)
                {
                    wireControl.instantiatedFrom = wirePrefabToUse;
                    ElectricManager.electricManager.electricUndoRedo.AddToUndoRedo(
                        true,
                        newWire,
                        wirePrefabToUse,
                        wireSegments,
                        newWire.transform.position,
                        newWire.transform.rotation
                    );
                }

                if (!continueWireAfterPlacement && ElectricManager.electricManager != null)
                    ElectricManager.electricManager.StopPlacement();
            }
            else if (numberOfSegment < wireMaxSegment)
            {
                LineRenderer lr = preview.GetComponent<LineRenderer>();
                lr.SetPosition(actualSegmentPosition, targetSegment);
                lr.positionCount++;
                actualSegmentPosition++;
                lr.SetPosition(actualSegmentPosition, targetSegment);

                numberOfSegment++;
                wireSegments.Add(targetSegment);
            }
        }

        public bool CanBuildThere(RaycastHit hit)
        {
            if (hit.transform == null) return false;

            var wireConnector = hit.transform.GetComponent<WireConnector>();

            if (!isPlacingWire)
                targetOne = null;

            targetTwo = null;

            Vector3 newHitPoint = hit.point + hit.normal * 0.01f;

            if (targetOne != null)
            {
                if (Vector3.Distance(wireSegments[wireSegments.Count - 1], hit.point) > wireMaxRange)
                    return false;

                if (wireConnector != null)
                {
                    Vector3 heading = hit.point - wireSegments[wireSegments.Count - 1];
                    if (Physics.Raycast(wireSegments[wireSegments.Count - 1], heading.normalized, out RaycastHit hit2, connectMaxRange, Physics.DefaultRaycastLayers))
                    {
                        if (hit2.transform != wireConnector.transform)
                            return false;
                    }
                }
                else if (Physics.Linecast(wireSegments[wireSegments.Count - 1], newHitPoint, Physics.DefaultRaycastLayers))
                    return false;
            }

            bool foundAttach = false;
            if (wireConnector != null)
            {
                if (!wireConnector.IsWireConnected())
                {
                    if (!isPlacingWire)
                    {
                        targetOne = wireConnector.transform;
                        targetOneIsInput = wireConnector.isInput;
                        foundAttach = true;
                    }
                    else
                    {
                        if (targetOne.parent.gameObject != wireConnector.transform.parent.gameObject && targetOneIsInput != wireConnector.isInput)
                        {
                            targetTwo = wireConnector.transform;
                            foundAttach = true;
                        }
                    }
                }
            }
            else
            {
                if (isPlacingWire && numberOfSegment < wireMaxSegment)
                {
                    targetSegment = newHitPoint;
                    foundAttach = true;
                }
            }

            if (!foundAttach)
                return false;

            return !Physics.Linecast(Camera.main.transform.position, newHitPoint, Physics.DefaultRaycastLayers);
        }
    }
}
