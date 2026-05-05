using UnityEngine;
using Unity.Cinemachine;

public class CameraSetup : MonoBehaviour
{
    [SerializeField] private PrefabPlacer prefabPlacer;
    void OnEnable() {prefabPlacer.OnPlayerSpawned += SetupCamera; }
    void OnDisable() {prefabPlacer.OnPlayerSpawned -= SetupCamera; }
    void SetupCamera()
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
