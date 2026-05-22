using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MinimapFollow : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private PrefabPlacer prefabPlacer;
    
    [Header("Réglages Caméra Minimap")]
    [SerializeField] private float height;

    [Header("Réglages Icône Joueur")]
    [SerializeField] private Sprite playerIconSprite;
    [SerializeField] private Color iconColor = Color.white;
    [SerializeField] private float iconScale = 5f;

    [Header("Zoom")]
    [SerializeField] private float normalSize;
    [SerializeField] private float tabSize; 

    private Transform playerTransform;
    private Transform playerIconTransform;
    private Transform mainCameraTransform;
    
    private Camera minimapCam;
    private float currentZoomMultiplier = 1f;

    void Awake()
    {
        minimapCam = GetComponent<Camera>();

        if (Camera.main != null) 
            mainCameraTransform = Camera.main.transform;
    }

    void Start()
    {
        if (minimapCam == null) minimapCam = GetComponent<Camera>();
        
        minimapCam.orthographicSize = normalSize;
        currentZoomMultiplier = 1f; 
    }

    public void SetTabZoom(bool isTabPressed)
    {
        if (minimapCam == null) minimapCam = GetComponent<Camera>();
       
        minimapCam.orthographicSize = isTabPressed ? tabSize : normalSize;
        UpdateAllIconsScale();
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
    
    public void UpdateAllIconsScale()
    {
        if (minimapCam == null) minimapCam = GetComponent<Camera>();
        float newZoomMultiplier = minimapCam.orthographicSize / normalSize; 
        if (playerIconTransform != null)
        {
            playerIconTransform.localScale = Vector3.one * (iconScale * newZoomMultiplier);
        }

        int minimapLayer = LayerMask.NameToLayer("MiniMapONLY");
        if (minimapLayer == -1) return; 

        SpriteRenderer[] allSprites = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);

        foreach (SpriteRenderer sr in allSprites)
        {
            if (sr.gameObject.layer == minimapLayer && sr.transform != playerIconTransform)
            {
                Vector3 currentScale = sr.transform.localScale;
                float baseScaleX = currentScale.x / currentZoomMultiplier;
                float baseScaleY = currentScale.y / currentZoomMultiplier;
                float baseScaleZ = currentScale.z / currentZoomMultiplier;

                sr.transform.localScale = new Vector3(
                    baseScaleX * newZoomMultiplier,
                    baseScaleY * newZoomMultiplier,
                    baseScaleZ * newZoomMultiplier
                );
            }
        }
        currentZoomMultiplier = newZoomMultiplier;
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

        float newZoomMultiplier = minimapCam.orthographicSize / normalSize;
        playerIconTransform.localScale = Vector3.one * (iconScale * newZoomMultiplier);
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