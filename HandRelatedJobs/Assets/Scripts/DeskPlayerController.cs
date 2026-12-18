using System;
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
            RaycastHit[] hits = new RaycastHit[3];
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            int hitCount = Physics.RaycastNonAlloc(ray, hits);
            float[] hitDistances = new float[hitCount];
            for(int k = 0; k<hitCount; k++)
            {
                hitDistances[k]=hits[k].distance;
            }
            Array.Sort(hitDistances, hits);
            if (hitCount > 0)
            {
                Debug.Log(hits[0].transform.name);    
            }
        }
    }
}
