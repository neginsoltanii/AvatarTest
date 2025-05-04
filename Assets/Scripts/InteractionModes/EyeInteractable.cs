using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class EyeInteractable : MonoBehaviour
{
    // Simple property to track hover state - no material changes
    public bool IsHovered { get; set; }

    void Start()
    {
        // Make sure Rigidbody is set to kinematic for the avatar
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }
}

