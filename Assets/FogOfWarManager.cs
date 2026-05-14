using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class FogOfWarRevealer : MonoBehaviour
{
    [Header("Fog Settings")]
    public int textureResolution = 512;
    public float revealRadius = 15f;
    [Range(0f, 1f)] public float edgeSoftness = 0.3f;

    [Header("Références")]
    [SerializeField] private PrefabPlacer prefabPlacer;

    private Texture2D _fogTexture;
    private Color[] _pixels;
    private Transform _playerTransform;

    void Awake()
    {
        _fogTexture = new Texture2D(textureResolution, textureResolution, TextureFormat.RGBA32, false);
        _fogTexture.filterMode = FilterMode.Bilinear;
        _fogTexture.wrapMode = TextureWrapMode.Clamp;

        _pixels = new Color[textureResolution * textureResolution];
        for (int i = 0; i < _pixels.Length; i++)
            _pixels[i] = Color.black;

        _fogTexture.SetPixels(_pixels);
        _fogTexture.Apply();
        GetComponent<MeshRenderer>().material.mainTexture = _fogTexture;
    }

    void OnEnable()  { if (prefabPlacer != null) prefabPlacer.OnPlayerSpawned += StartFollowing; }
    void OnDisable() { if (prefabPlacer != null) prefabPlacer.OnPlayerSpawned -= StartFollowing; }

    void StartFollowing()
    {
        if (GameManager.Instance != null && GameManager.Instance.player != null)
            _playerTransform = GameManager.Instance.player.centerPoint;
    }

    void Update()
    {
        if (_playerTransform == null) return;

        Vector3 origin = new Vector3(_playerTransform.position.x, 100f, _playerTransform.position.z);
        Ray ray = new Ray(origin, Vector3.down);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 200f) && hit.collider.gameObject == gameObject)
        {
            Vector2 uv = hit.textureCoord;
            int cx = Mathf.RoundToInt(uv.x * (textureResolution - 1));
            int cy = Mathf.RoundToInt(uv.y * (textureResolution - 1));
            PaintAt(cx, cy);
        }
    }

    private void PaintAt(int cx, int cy)
    {
        float planeWorldSize = transform.localScale.x * 10f;
        float pixelsPerUnit = (float)textureResolution / planeWorldSize;
        int rHard = Mathf.RoundToInt(revealRadius * pixelsPerUnit);
        int rSoft = Mathf.RoundToInt(rHard * (1f + edgeSoftness));

        bool changed = false;

        for (int y = cy - rSoft; y <= cy + rSoft; y++)
        for (int x = cx - rSoft; x <= cx + rSoft; x++)
        {
            if (x < 0 || x >= textureResolution || y < 0 || y >= textureResolution) continue;

            float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
            float alpha = dist <= rHard ? 0f
                : dist <= rSoft ? (dist - rHard) / (rHard * edgeSoftness)
                : -1f;

            if (alpha < 0f) continue;

            int idx = y * textureResolution + x;
            if (alpha < _pixels[idx].a)
            {
                _pixels[idx].a = alpha;
                changed = true;
            }
        }

        if (changed)
        {
            _fogTexture.SetPixels(_pixels);
            _fogTexture.Apply();
        }
    }

    void OnDestroy() { if (_fogTexture != null) Destroy(_fogTexture); }
}