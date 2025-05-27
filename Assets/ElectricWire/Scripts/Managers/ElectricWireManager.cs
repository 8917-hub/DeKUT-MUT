// (c8)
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

        [SerializeField] private GameObject wirePrefab;
        [SerializeField] private CircuitManager circuitManager;

        private bool isPlacingWire = false;
        private int numberOfSegment = 0;
        private Transform targetOne;
        private bool targetOneIsInput = false;
        private Transform targetTwo;
        private List<Vector3> wireSegments = new List<Vector3>();
        private Vector3 targetSegment;
        private GameObject preview;
        private int actualSegmentPosition = 1;

        public void Startup(GameObject newWireGameObject)
        {
            wirePrefab = newWireGameObject;
        }

        private void Update()
        {
            RaycastHit hit;
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
                Physics.Raycast(mouseRay, out hit, buildRange, Physics.DefaultRaycastLayers);
            }
            else
            {
                Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, buildRange, Physics.DefaultRaycastLayers);
            }

            if (hit.transform != null && makeConnectorGlow)
            {
                WireConnector wireConnector = hit.transform.GetComponent<WireConnector>();
                if (wireConnector != null)
                    wireConnector.EnableGlow();
            }

            if (preview != null)
            {
                if (Input.GetMouseButtonDown(1))
                {
                    isPlacingWire = false;
                    Destroy(preview);
                    return;
                }

                if (Vector3.Distance(Camera.main.transform.position, hit.point) <= buildRange)
                    preview.GetComponent<LineRenderer>().SetPosition(actualSegmentPosition, hit.point);
                else
                {
                    Vector3 inFront = Camera.main.transform.position + Camera.main.transform.forward * buildRange;
                    preview.GetComponent<LineRenderer>().SetPosition(actualSegmentPosition, inFront);
                }

                bool canBuild = CanBuildThere(hit);
                foreach (Renderer renderer in preview.GetComponentsInChildren<Renderer>())
                    renderer.material.color = canBuild ? canBuildColor : cantBuildColor;
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current.IsPointerOverGameObject())
                    return;

                if (CanBuildThere(hit))
                    PlaceWire();

                GameObject go = Instantiate(wirePrefab);
                go.GetComponent<WireControl>().SetupLine(wireSegments);

                if (circuitManager != null)
                    go.transform.SetParent(circuitManager.transform);
                else
                    go.transform.SetParent(ElectricManager.electricManager.allConstructionParent.transform);

                if (circuitManager != null)
                    circuitManager.CheckCircuitState();
                else
                    Debug.LogWarning("CircuitManager reference is missing!");

                return;
            }

            if (Input.GetMouseButtonDown(1))
            {
                Destroy(preview);
                ElectricManager.electricManager.StopPlacement();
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

                GameObject newWire = Instantiate(wirePrefab);
                WireControl wireControl = newWire.GetComponent<WireControl>();

                wireControl.SetupLine(wireSegments);

                if (circuitManager != null)
                    newWire.transform.SetParent(circuitManager.transform);
                else
                    newWire.transform.SetParent(ElectricManager.electricManager.allConstructionParent.transform);

                if (ElectricManager.electricManager.electricUndoRedo != null && !wireControl.skipUndoRedo)
                {
                    wireControl.instantiatedFrom = wirePrefab;
                    ElectricManager.electricManager.electricUndoRedo.AddToUndoRedo(
                        true,
                        newWire,
                        wirePrefab,
                        wireSegments,
                        newWire.transform.position,
                        newWire.transform.rotation
                    );
                }

                if (!continueWireAfterPlacement)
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
