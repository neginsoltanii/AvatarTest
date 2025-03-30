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

//Youtube Tutorial

//using UnityEngine;
//using UnityEngine.Events;

//[RequireComponent(typeof(Collider))]
//[RequireComponent(typeof(Rigidbody))]

//public class EyeInteractable : MonoBehaviour
//{

//    public bool IsHovered { get; set; }


//    //in the case that we are interacting with this object, I wanna apply an action
//    [SerializeField]
//    private UnityEvent<GameObject> OnObjectHover;

//    [SerializeField]
//    private Material OnHoverActiveMaterial;

//    [SerializeField]
//    private Material OnHoverInactiveMaterial;

//    private MeshRenderer meshRenderer;

//    // Start is called before the first frame update
//    void Start() => meshRenderer = GetComponent<MeshRenderer>();


//    // Update is called once per frame
//    void Update()
//    {
//        if (IsHovered)
//        {
//            meshRenderer.material = OnHoverActiveMaterial;

//            //we pass gameObject to make sure that we know which obj is the one colliding with raycast
//            OnObjectHover?.Invoke(gameObject);
//        }
//        else
//        {
//            meshRenderer.material = OnHoverInactiveMaterial;
//        }

//    }
//}