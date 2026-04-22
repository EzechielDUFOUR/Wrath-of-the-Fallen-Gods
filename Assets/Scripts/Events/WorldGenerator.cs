using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Transform indicatorParent;
    void Awake()
    {
        GameObject playerGO = Instantiate(player, new Vector3(0,3,0), Quaternion.identity);
        playerGO.name = "Player";

        PlayerHealth playerHealth = playerGO.GetComponent<PlayerHealth>();
        if(playerHealth != null) playerHealth.indicatorParent = indicatorParent;
        //playerGO.GetComponent<PlayerMovement>().cameraTransform = camera;
    }
}
