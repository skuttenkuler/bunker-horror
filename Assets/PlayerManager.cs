using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    PlayerCamera playerCamera;
    InputManager inputManager;
    private void Awake()
    {
        playerCamera = FindAnyObjectByType<PlayerCamera>();
        inputManager = GetComponent<InputManager>();
    }

    private void Update()
    {
        inputManager.HandleInputs();
    }
    private void LateUpdate()
    {
        playerCamera.HandleCameraMovement();
    }
}
