using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LadderClimbController : MonoBehaviour
{
    public float climbSpeed = 2f;
    public float sideMoveSpeed = 2f;
    //public LayerMask ladderLayer;
    [Range(0f, 1f)] public float directionalThreshold = 0.5f;

    private CharacterController _controller;
    private StarterAssetsInputs _input;
    private Transform cameraTransform;


    private bool isClimbing = false;
    public bool IsClimbing => isClimbing;
    private Vector3 climbDirection = Vector3.zero;
    private Vector3 originalGravity;
    //private float originalStepOffset;

    private int ladderZoneCount = 0;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
        _input = GetComponent<StarterAssetsInputs>();
        cameraTransform = Camera.main.transform;
        
        //originalStepOffset = _controller.stepOffset;
    }

    private void Update()
    {
        Climbing();
    }

    private void LateUpdate()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ladder"))
        {
            ladderZoneCount++;
            if (ladderZoneCount == 1)
                StartClimbing();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ladder"))
        {
            ladderZoneCount--;
            if (ladderZoneCount <= 0)
            {
                ladderZoneCount = 0;
                StopClimbing();
            }
            
        }
    }

    private void Climbing()
    {
        if (!isClimbing) return;

        Vector3 cameraDirection = cameraTransform.forward.normalized;
        float vertical = cameraDirection.y;
        Vector3 horizontalDirection = new Vector3(cameraDirection.x, 0f, cameraDirection.z).normalized;
        Vector3 forward;

        if (vertical > directionalThreshold)
        {
            forward = Vector3.up;
        }
        else if (vertical < -directionalThreshold)
        {
            forward = Vector3.down;
        }
        else
        {
            forward = horizontalDirection;
        }

        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        Vector2 moveInput = _input.move;
        Vector3 moveDirection = (forward * moveInput.y) + (right * moveInput.x);
        _controller.Move(moveDirection * climbSpeed * Time.deltaTime);

        if (_input.climbRelease)
        {
            StopClimbing();
        }
    }

    private void StartClimbing()
    {
        isClimbing = true;
    }

    private void StopClimbing()
    {
        isClimbing = false;
    }
}
