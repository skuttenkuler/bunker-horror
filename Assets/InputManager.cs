using UnityEngine;

public class InputManager : MonoBehaviour
{
    PlayerControls playerControls;
    AnimatorManager animatorManager;
    
    [Header("Player Movement")]
    public float horizontalInput;
    public float verticalInput;
    private Vector2 movementInput;
    
    [Header("Camera Rotation")]
    public float horizontalCameraInput;
    public float verticalCameraInput;
    private Vector2 cameraInput;

    private void Awake()
    {
        animatorManager = GetComponent<AnimatorManager>();
    }

    private void OnEnable()
    {
        if (playerControls == null)
        {
            playerControls = new PlayerControls();
            playerControls.PlayerMovement.Movement.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
            playerControls.PlayerMovement.Camera.performed += ctx => cameraInput = ctx.ReadValue<Vector2>();
        }
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    public void HandleInputs()
    {
        //handle movement
        HandleMovementInput();
        //handle camera
        HandleCameraInput();
        //handle run
        //handle sprint
    }

    private void HandleMovementInput()
    {
        horizontalInput = movementInput.x;
        verticalInput = movementInput.y;
        animatorManager.HandleAnimatorValues(horizontalInput, verticalInput);
    }

    private void HandleCameraInput()
    {
        horizontalCameraInput = cameraInput.x;
        verticalCameraInput = cameraInput.y;
    }
}
