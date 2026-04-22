using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    void Update() 
    {
    // La bulle regarde exactement dans la même direction que la caméra
    transform.forward = Camera.main.transform.forward;
    }
}