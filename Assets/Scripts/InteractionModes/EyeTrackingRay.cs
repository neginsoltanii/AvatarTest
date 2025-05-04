

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class EyeTrackingRay : MonoBehaviour
{
    [SerializeField] private float rayDistance = 5.0f;
    [SerializeField] private float rayWidth = 0.01f;
    [SerializeField] private LayerMask layerstoInclude = -1; // Default to everything
    [SerializeField] private Color rayColorDefaultState = Color.yellow;
    [SerializeField] private Color rayColorHoverState = Color.red;
    [SerializeField] private string targetTag = "AIAgent"; // Add tag targeting

    private LineRenderer lineRenderer;
    private List<EyeInteractable> eyeInteractables = new List<EyeInteractable>();

    // Visual indicator for debugging without console
    private GameObject debugSphere;
    [SerializeField] private bool showDebugSphere = true;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        SetupRay();

        // Create visual debug indicator
        debugSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        debugSphere.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
        debugSphere.GetComponent<Collider>().enabled = false;
        debugSphere.GetComponent<Renderer>().material.color = Color.magenta;
        debugSphere.SetActive(false); // Start hidden

        Debug.Log("Eye tracking ray initialized");
    }

    void SetupRay()
    {
        lineRenderer.useWorldSpace = false;
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = rayWidth;
        lineRenderer.endWidth = rayWidth;
        lineRenderer.startColor = rayColorDefaultState;
        lineRenderer.endColor = rayColorDefaultState;
        lineRenderer.SetPosition(0, Vector3.zero);
        lineRenderer.SetPosition(1, new Vector3(0, 0, rayDistance));
    }

    void FixedUpdate()
    {
        RaycastHit hit;
        Vector3 rayCastDirection = transform.TransformDirection(Vector3.forward) * rayDistance;

        if (Physics.Raycast(transform.position, rayCastDirection, out hit, Mathf.Infinity, layerstoInclude))
        {
            // Place debug sphere at hit point
            if (showDebugSphere)
            {
                debugSphere.transform.position = hit.point;
                debugSphere.SetActive(true);
            }

            // IMPORTANT FIX: Only consider objects with EyeInteractable component AND matching tag (if specified)
            var eyeInteractable = hit.transform.GetComponent<EyeInteractable>();
            bool isValidTarget = eyeInteractable != null &&
                               (string.IsNullOrEmpty(targetTag) || hit.transform.CompareTag(targetTag));

            if (isValidTarget)
            {
                // Log hit for debugging (uncomment if needed)
                Debug.Log($"Eye gaze hit valid target: {hit.transform.name} at distance {hit.distance:F2}");

                // Clear hover state from other interactables
                foreach (var obj in eyeInteractables)
                {
                    if (obj != eyeInteractable)
                    {
                        obj.IsHovered = false;
                    }
                }

                // Clear the list and add the current one
                eyeInteractables.Clear();
                eyeInteractables.Add(eyeInteractable);

                // Set this object as hovered
                eyeInteractable.IsHovered = true;

                // Change debug sphere color for valid targets
                if (showDebugSphere)
                {
                    debugSphere.GetComponent<Renderer>().material.color = Color.green;
                }

                // Change ray color to indicate valid hit
                lineRenderer.startColor = rayColorHoverState;
                lineRenderer.endColor = rayColorHoverState;
            }
            else
            {
                // Hit something but not a valid target
                if (showDebugSphere)
                {
                    debugSphere.GetComponent<Renderer>().material.color = Color.magenta;
                }

                // Clear all hover states
                foreach (var obj in eyeInteractables)
                {
                    if (obj != null)
                    {
                        obj.IsHovered = false;
                    }
                }
                eyeInteractables.Clear();

                // Keep ray default color for invalid hits
                lineRenderer.startColor = rayColorDefaultState;
                lineRenderer.endColor = rayColorDefaultState;
            }
        }
        else
        {
            // Nothing hit - hide debug sphere
            if (showDebugSphere)
            {
                debugSphere.SetActive(false);
            }

            // Clear all hover states
            foreach (var obj in eyeInteractables)
            {
                if (obj != null)
                {
                    obj.IsHovered = false;
                }
            }
            eyeInteractables.Clear();

            // Reset ray color
            lineRenderer.startColor = rayColorDefaultState;
            lineRenderer.endColor = rayColorDefaultState;
        }
    }

    private void OnDestroy()
    {
        if (debugSphere != null)
        {
            Destroy(debugSphere);
        }
    }
}