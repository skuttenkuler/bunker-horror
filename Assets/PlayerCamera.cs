using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public InputManager inputManager;
    
    public Transform cameraPivot;
    public Camera cameraObject;
    public GameObject player;

    private Vector3 cameraFollowVelocity = Vector3.zero;
    private Vector3 targetPosition;
    private Vector3 cameraRotation;
    private Quaternion targetRotation;
    
    [Header("Camera Speed")]
    public float cameraSmoothTime = 0.2f;

    private float lookVertical;
    private float lookHorizontal;
    private float maxPivotAngle = 15;
    private float minPivotAngle = -15;
    
    public void HandleCameraMovement()
    {
        //follow player
        FollowPlayer();
        //rotate camera
        RotateCamera();
    }

    private void FollowPlayer()
    {
        targetPosition = Vector3.SmoothDamp(transform.position, player.transform.position, ref cameraFollowVelocity, cameraSmoothTime * Time.deltaTime);
        transform.position = targetPosition;
    }

    private void RotateCamera()
    {
        lookVertical = lookVertical + (inputManager.verticalCameraInput);
        lookHorizontal = lookHorizontal + (inputManager.horizontalCameraInput);
        lookHorizontal = Mathf.Clamp(lookHorizontal, minPivotAngle, maxPivotAngle);

        cameraRotation = Vector3.zero;
        cameraRotation.y = lookVertical;
        targetRotation = Quaternion.Euler(cameraRotation);
        targetRotation = Quaternion.Slerp(transform.rotation, targetRotation, cameraSmoothTime);

        cameraRotation = Vector3.zero;
        cameraRotation.x = lookHorizontal;
        targetRotation = Quaternion.Euler(cameraRotation);
        targetRotation = Quaternion.Slerp(cameraPivot.localRotation, targetRotation, cameraSmoothTime);
        cameraPivot.localRotation = targetRotation;
    }
}
