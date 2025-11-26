using StarterAssets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ObjectPicker : MonoBehaviour
{
    public float pickUpDistance = 3f;
    public float carryForce = 500f;
    public LayerMask pickupMask;
    public float minHoldDistance = 1.5f;
    public float scrollSensitivity = 0.5f;
    public float rotationSpeed = 15f;

    private Rigidbody carriedObject;
    private Camera playerCamera;
    private PlayerInput playerInput;
    private InputAction pickAction;
    private float holdDistance;
    private float maxHoldDistance => pickUpDistance + 1f;
    private InputAction scrollAction;
    private InputAction rotateAction;

    private Transform highlight;
    private Transform selection;
    private RaycastHit raycastHit;

    private void Awake()
    {
        playerCamera = Camera.main;
        playerInput = GetComponent<PlayerInput>();
        pickAction = playerInput.actions["Interact"]; // "Pick" action'ı Input System'da tanımlı olmalı
        scrollAction = playerInput.actions["Scroll"]; // test
        rotateAction = playerInput.actions["RotateObject"];
    }

    private void OnEnable()
    {
        pickAction.performed += TryPickOrDrop;
    }

    private void OnDisable()
    {
        pickAction.performed -= TryPickOrDrop;
    }

    private void Update()
    {
        GetComponent<StarterAssetsInputs>().isCameraLocked = rotateAction.IsPressed();

        if (highlight != null)
        {
            highlight.gameObject.GetComponent<Outline>().enabled = false;
            highlight = null;
        }

        if (carriedObject == null)
        {
            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (!EventSystem.current.IsPointerOverGameObject() && Physics.Raycast(ray, out raycastHit, pickUpDistance, pickupMask))
            {
                highlight = raycastHit.transform;
                if (highlight != selection)
                {
                    if (highlight.gameObject.GetComponent<Outline>() != null)
                    {
                        highlight.gameObject.GetComponent<Outline>().enabled = true;
                    }
                    else
                    {
                        Outline outline = highlight.gameObject.AddComponent<Outline>();
                        outline.enabled = true;
                        highlight.gameObject.GetComponent<Outline>().OutlineColor = Color.magenta;
                        highlight.gameObject.GetComponent<Outline>().OutlineWidth = 7.0f;
                    }
                }
                else
                {
                    highlight = null;
                }
            }
        }
        else if (carriedObject != null)
        {
            float scrollDelta = scrollAction.ReadValue<float>();

            if (Mathf.Abs(scrollDelta) > 0.01f)
            {
                holdDistance += scrollDelta * scrollSensitivity;
                holdDistance = Mathf.Clamp(holdDistance, minHoldDistance, maxHoldDistance);
            }

            if (rotateAction.IsPressed())
            {
                // Mouse hareketini oku
                Vector2 mouseDelta = Mouse.current.delta.ReadValue();

                // Döndürme
                float yaw = mouseDelta.x * rotationSpeed * Time.deltaTime;     // sağ-sol
                float pitch = -mouseDelta.y * rotationSpeed * Time.deltaTime;  // yukarı-aşağı

                // Objeyi döndür (global değil, local olarak uygula)
                carriedObject.rotation *= Quaternion.Euler(pitch, yaw, 0);
            }
        }
    }

    private void FixedUpdate()
    {
        if (carriedObject)
        {
            Vector3 origin = playerCamera.transform.position;
            Vector3 direction = playerCamera.transform.forward;

            // İlk ölçülen mesafeye göre pozisyon belirle
            Vector3 targetPos = origin + direction * holdDistance;

            Vector3 moveDir = targetPos - carriedObject.position;

            carriedObject.Sleep();
            carriedObject.AddForce(moveDir * carryForce * Time.fixedDeltaTime, ForceMode.VelocityChange);
        }
        /*if (carriedObject)
        {
            Vector3 origin = playerCamera.transform.position;
            Vector3 direction = playerCamera.transform.forward;

            Vector3 targetPos = origin + direction * holdDistance;
            Vector3 moveDir = (targetPos - carriedObject.position);

            // Yalnızca kuvvet uygulayarak taşı
            carriedObject.AddForce(moveDir * carryForce * Time.fixedDeltaTime, ForceMode.VelocityChange);
        }*/

    }

    private void TryPickOrDrop(InputAction.CallbackContext context)
    {
        if (carriedObject != null)
        {
            carriedObject = null; // Bırak
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, pickUpDistance, pickupMask))
        {
            Rigidbody rb = hit.rigidbody;
            if (rb != null)
            {
                carriedObject = rb;
                holdDistance = Vector3.Distance(playerCamera.transform.position, carriedObject.position);
            }
        }
    }
}
