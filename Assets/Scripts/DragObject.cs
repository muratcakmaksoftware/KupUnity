using UnityEngine;
using UnityEngine.InputSystem;


public class ObjectGrabber : MonoBehaviour
{
    public float pickupRange = 3f;

    [Header("Kamera Objesi (Transform olarak ver)")]
    public Transform referenceCamera;
    private Quaternion holdRotationOffset;

    private GameObject heldObject;
    private Rigidbody heldObjectRb;
    private Vector3 holdOffset;

    private PlayerInput playerInput;
    private InputAction interactAction;


    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        interactAction = playerInput.actions["Interact"];
    }

    void OnEnable()
    {
        interactAction.performed += OnInteract;
        interactAction.Enable();
    }

    void OnDisable()
    {
        interactAction.performed -= OnInteract;
        interactAction.Disable();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (heldObject == null)
            TryPickup();
        else
            DropObject();
    }

    public void OnInteract()
    {
        OnInteract(new InputAction.CallbackContext());
    }

    void TryPickup()
    {
        if (referenceCamera == null)
        {
            Debug.LogWarning("Reference Camera atanmadý!");
            return;
        }

        Ray ray = new Ray(referenceCamera.position, referenceCamera.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange))
        {
            if (hit.collider.CompareTag("Pickup"))
            {
                heldObject = hit.collider.gameObject;
                heldObjectRb = heldObject.GetComponent<Rigidbody>();

                if (heldObjectRb != null)
                {
                    heldObjectRb.useGravity = false;
                    heldObjectRb.freezeRotation = true;
                }

                holdOffset = referenceCamera.InverseTransformPoint(heldObject.transform.position);

                // Kamera ile obje arasýndaki dönme farkýný kaydet
                holdRotationOffset = Quaternion.Inverse(referenceCamera.rotation) * heldObject.transform.rotation;
            }
        }
    }

    void DropObject()
    {
        if (heldObjectRb != null)
        {
            heldObjectRb.useGravity = true;
            heldObjectRb.freezeRotation = false;
        }

        heldObject = null;
        heldObjectRb = null;
    }

    void Update()
    {
        if (heldObject != null && referenceCamera != null)
        {
            // Konum
            heldObject.transform.position = referenceCamera.TransformPoint(holdOffset);

            // Dönüþ
            heldObject.transform.rotation = referenceCamera.rotation * holdRotationOffset;
        }
    }
}
