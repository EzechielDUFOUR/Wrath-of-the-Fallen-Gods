using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    [SerializeField] private PrefabPlacer prefabPlacer;
    [SerializeField] private float height = 25f;
    
    private Transform playerTransform;

    void OnEnable() { if (prefabPlacer != null) prefabPlacer.OnPlayerSpawned += StartFollowing; }
    void OnDisable() { if (prefabPlacer != null) prefabPlacer.OnPlayerSpawned -= StartFollowing; }

    void StartFollowing()
    {
        // On récupère le transform du joueur
        if (GameManager.Instance.player != null)
        {
            playerTransform = GameManager.Instance.player.centerPoint;
        }
    }

    void LateUpdate()
    {
        // Si on a trouvé le joueur, on se colle au-dessus de lui à chaque frame
        if (playerTransform != null)
        {
            // On suit X et Z du joueur, mais on garde notre hauteur fixe
            transform.position = new Vector3(playerTransform.position.x, height, playerTransform.position.z);
            
            // On force la caméra à regarder pile vers le bas
            transform.rotation = Quaternion.Euler(90f, playerTransform.eulerAngles.y, 0f);
        }
    }
}