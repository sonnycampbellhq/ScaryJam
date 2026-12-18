using UnityEngine;
using UnityEngine.InputSystem;

public class DeskPlayerController : MonoBehaviour
{
    InputAction click;
    Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        click = InputSystem.actions.FindAction("Click");
        cam = GetComponentInChildren<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (click.triggered)
        {
            RaycastHit[] hits = new RaycastHit[2];
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            int hitCount = Physics.RaycastNonAlloc(ray, hits);
            if (hitCount > 0)
            {
                Debug.Log(hits[0].transform.name);    
            }
        }
    }
}
