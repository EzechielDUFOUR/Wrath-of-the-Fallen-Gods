using UnityEngine;
using Unity.Cinemachine;

public class CameraSetup : MonoBehaviour
{
    void Start()
    {
        PlayerSetup player = GameManager.Instance.player;
        if (player != null)
        {
            CinemachineCamera vCam = GetComponent<CinemachineCamera>();
            
            if (vCam != null)
            {
                vCam.Follow = player.centerPoint;
                vCam.LookAt = player.centerPoint;
            }
        }
    }
}
