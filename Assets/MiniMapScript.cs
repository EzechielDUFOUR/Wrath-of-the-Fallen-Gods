using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MinimapFollow : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private PrefabPlacer prefabPlacer;
    
    [Header("Réglages Caméra Minimap")]
    [SerializeField] private float height = 25f;

    [Header("Réglages Icône Joueur")]
    [SerializeField] private Sprite playerIconSprite;
    [SerializeField] private Color iconColor = Color.white;
    [SerializeField] private float iconScale = 5f;

    private Transform playerTransform;
    private Transform playerIconTransform;
    private Transform mainCameraTransform; // Pour copier la rotation du regard

    void Awake()
    {
        // On récupère la caméra principale (celle du joueur)
        if (Camera.main != null) 
            mainCameraTransform = Camera.main.transform;
    }

    void OnEnable() { if (prefabPlacer != null) prefabPlacer.OnPlayerSpawned += StartFollowing; }
    void OnDisable() { if (prefabPlacer != null) prefabPlacer.OnPlayerSpawned -= StartFollowing; }

    void StartFollowing()
    {
        if (GameManager.Instance != null && GameManager.Instance.player != null)
        {
            playerTransform = GameManager.Instance.player.centerPoint;
            CreatePlayerIcon();
        }
    }

    void CreatePlayerIcon()
    {
        if (playerIconSprite == null) return;

        GameObject iconObj = new GameObject("Minimap_PlayerIcon");
        iconObj.transform.SetParent(playerTransform);
        iconObj.transform.localPosition = new Vector3(0, 5f, 0); 
        iconObj.transform.localScale = Vector3.one * iconScale;

        SpriteRenderer sr = iconObj.AddComponent<SpriteRenderer>();
        sr.sprite = playerIconSprite;
        sr.color = iconColor;

        int layerIndex = LayerMask.NameToLayer("MiniMapONLY");
        if (layerIndex != -1) iconObj.layer = layerIndex;

        playerIconTransform = iconObj.transform;
    }

    void LateUpdate()
    {
        if (playerTransform == null) return;

        // 1. POSITION : La caméra de la minimap suit le joueur
        transform.position = new Vector3(playerTransform.position.x, height, playerTransform.position.z);

        // 2. ROTATION : On récupère l'angle Y de la caméra principale (le regard)
        float rotationY = 0f;
        if (mainCameraTransform != null)
        {
            rotationY = mainCameraTransform.eulerAngles.y;
        }

        // Appliquer la rotation à la caméra de la Minimap (Effet boussole)
        transform.rotation = Quaternion.Euler(90f, rotationY, 0f);

        // 3. FIXATION DE L'ICÔNE : 
        // Comme l'icône est enfant du joueur (qui ne tourne pas), 
        // et que la caméra de la minimap tourne déjà, l'icône doit rester "droite" 
        // par rapport à la caméra pour toujours pointer vers le "haut" de la minimap.
        if (playerIconTransform != null)
        {
            // On force l'icône à pointer vers le haut de l'écran de la minimap
            playerIconTransform.rotation = Quaternion.Euler(90f, rotationY, 0f);
        }
    }
}