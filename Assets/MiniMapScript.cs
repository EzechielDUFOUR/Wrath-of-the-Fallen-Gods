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

    [Header("Zoom")]
    [SerializeField] private float normalSize = 50f;
    [SerializeField] private float tabSize = 200f;

    private Transform playerTransform;
    private Transform playerIconTransform;
    private Transform mainCameraTransform;
    
    private Camera minimapCam;

    void Awake()
    {
        
        minimapCam = GetComponent<Camera>();

        if (Camera.main != null) 
            mainCameraTransform = Camera.main.transform;
    }

    public void SetTabZoom(bool isTabPressed)
    {
        if (minimapCam == null) minimapCam = GetComponent<Camera>();
       
        minimapCam.orthographicSize = isTabPressed ? tabSize : normalSize;
       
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
        iconObj.transform.localPosition = new Vector3(0, 30f, 0); 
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

        transform.position = new Vector3(playerTransform.position.x, height, playerTransform.position.z);

        float rotationY = 0f;
        if (mainCameraTransform != null)
        {
            rotationY = mainCameraTransform.eulerAngles.y;
        }

        transform.rotation = Quaternion.Euler(90f, rotationY, 0f);

        if (playerIconTransform != null)
        {
            playerIconTransform.rotation = Quaternion.Euler(90f, rotationY, 0f);
        }
    }
}