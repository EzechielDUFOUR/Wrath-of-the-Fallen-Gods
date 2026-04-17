using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public GameObject player;
    void Awake()
    {
        GameObject playerGO = Instantiate(player, new Vector3(0,3,0), Quaternion.identity);
        playerGO.name = "Player";
        //playerGO.GetComponent<PlayerMovement>().cameraTransform = camera;
    }
}
