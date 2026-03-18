using UnityEngine;
using Unity.Cinemachine;

public class CameraSetup : MonoBehaviour
{
    void Start()
    {
        PlayerSetup player = GameManager.Instance.player;
        if (player != null)
        {
            // On récupère le nouveau composant principal de Cinemachine 3
            CinemachineCamera vCam = GetComponent<CinemachineCamera>();
            
            if (vCam != null)
            {
                // On dit à la caméra de suivre et de regarder le Transform global du joueur
                vCam.Follow = player.centerPoint;
                vCam.LookAt = player.centerPoint;
            }
        }
    }
}
