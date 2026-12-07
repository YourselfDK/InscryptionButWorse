using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class CameraController : MonoBehaviour
{
    private Vector2 playerInput;

    // Store ref to character controller
    // Fill in inspector
    [SerializeField] CharacterController controller;

    // Rotation speed
    [SerializeField] private float playerRotation = 40f;

    InputAction turnAction;

    public Transform cameraPivot;

    private void Start()
    {
        turnAction = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        Vector2 moveValue = turnAction.ReadValue<Vector2>();

        // Turn player left and right
        transform.Rotate(
            Vector3.up,
            playerRotation * moveValue.x * Time.deltaTime,
            Space.World
        );

        // Look up and down
        cameraPivot.Rotate(
            Vector3.right,
            -playerRotation * moveValue.y * Time.deltaTime,
            Space.Self
        );
    }
}
