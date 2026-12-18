using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RunPlayerController : MonoBehaviour
{
    InputAction move;
    float moveSpeed = 3;

    Vector2 mouseMovement;
    float camSensitivity = 0.25f;
    float xRotation=0;
    float yRotation=0;
    [SerializeField]
    Camera camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        move = InputSystem.actions.FindAction("Move");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible=false;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 movement = move.ReadValue<Vector2>();
        if (movement != Vector2.zero)
        {
            transform.position+=new Vector3(movement.x, 0, movement.y)*Time.deltaTime*moveSpeed;
        }

        mouseMovement = Mouse.current.delta.ReadValue();
        
        if(mouseMovement!= Vector2.zero)
        {
            xRotation = xRotation-mouseMovement.y;
            yRotation = yRotation+mouseMovement.x;

            xRotation = Mathf.Clamp(xRotation, -90, 90);

            transform.rotation = Quaternion.Euler(0, yRotation, 0);
            camera.transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        }
    }
}
