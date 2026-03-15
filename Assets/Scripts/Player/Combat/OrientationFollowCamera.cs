using UnityEngine;

public class OrientationFollowCamera : MonoBehaviour
{
    public Transform cameraTransform;

    void Update()
    {
        // Oriente l'objet selon la direction horizontale de la caméra
        Vector3 forward = cameraTransform.forward;
        forward.y = 0; // Ignore la rotation verticale
        forward.Normalize();
        transform.forward = forward;
    }
}