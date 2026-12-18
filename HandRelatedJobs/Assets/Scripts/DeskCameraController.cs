using UnityEngine;
using UnityEngine.InputSystem;

public class DeskCameraController : MonoBehaviour
{
    [SerializeField]
    Vector3[] camPositions;
    
    [SerializeField]
    Vector3[] camRotations;

    Vector3 targetPosition;
    Vector3 targetRotation;

    InputAction movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movement = InputSystem.actions.FindAction("move");
        targetPosition=camPositions[0];
        targetRotation=camRotations[0];
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveDir = movement.ReadValue<Vector2>();
        if (moveDir.y > 0)
        {
            changePosition(1);
        }
        else if (moveDir.y < 0)
        {
            changePosition(0);
        }

        transform.localPosition=Vector3.Lerp(transform.localPosition, targetPosition, 0.2f);
        transform.localEulerAngles=Vector3.Lerp(transform.localEulerAngles, targetRotation, 0.2f);
    }

    void changePosition(int whichPos)
    {
        targetPosition=camPositions[whichPos];
        targetRotation=camRotations[whichPos];
    }
}
