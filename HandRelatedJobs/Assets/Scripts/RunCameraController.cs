using UnityEngine;

public class RunCameraController : MonoBehaviour
{
    [SerializeField]
    Transform targetPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position=targetPos.transform.position;
    }
}
