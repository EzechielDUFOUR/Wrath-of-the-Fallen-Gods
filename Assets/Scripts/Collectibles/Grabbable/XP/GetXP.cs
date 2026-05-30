using UnityEngine;

public class GetXP : MonoBehaviour
{

    [Header("Gradient Mapping")]
    [SerializeField] private int exactGradientRendererIndex = 1; // renderer2
    [SerializeField, Range(-1f, 1f)] private float otherHueOffset = 0f;
    [SerializeField, Range(-1f, 1f)] private float otherSatOffset = -0.25f;
    [SerializeField, Range(-1f, 1f)] private float otherValOffset = 0.2f;
    [SerializeField, Range(0f, 1f)] private float otherMinAlpha = 0.25f;
    
    [Header("Colors")]
    [SerializeField] private Gradient xpGradient;
    [SerializeField] private Renderer[] renderers;
    [SerializeField, Range(0f, 1f)] private float tintStrength = 0.6f;

    [SerializeField] private float minXpForGradient = 1f;
    [SerializeField] private float maxXpForGradient = 40f;

    private static readonly int BaseColorProp = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorProp = Shader.PropertyToID("_Color");
    private static readonly int EmissionProp = Shader.PropertyToID("_EmissionColor");

    private Material[] runtimeMaterials;
    private Color[] originalBase;
    private bool[] transparentRenderer;

    public PlayerLevel playerLevel;

    private PlayerSetup player;
    private Transform center;
    private float maxAttractSpeed;
    private float attractSpeed;
    private float acceleration = 20f;
    private bool isAttracted = false;

    [SerializeField] private Collider triggerCollider;
    private bool consumed;

    [SerializeField] private int xpValue = 1;

    void Awake()
    {
        if (triggerCollider == null) triggerCollider = GetComponent<Collider>();
        CacheRuntimeMaterials();
        UpdateColor();
    }

    public bool IsMergeLocked => consumed;

    public void MarkMerged()
    {
        if (consumed) return;
        consumed = true;
        if (triggerCollider != null) triggerCollider.enabled = false;
    }

    void OnDestroy()
    {
        if (runtimeMaterials == null) return;

        for (int i = 0; i < runtimeMaterials.Length; i++)
        {
            if (runtimeMaterials[i] != null)
                Destroy(runtimeMaterials[i]);
        }
    }
    
    void Update()
    {
        if(isAttracted && player != null)
        {
            Vector3 dir = center.transform.position - transform.position;
            maxAttractSpeed = 3f * PlayerData.Instance.moveSpeed * PlayerData.Instance.coefMoveSpeed;
            attractSpeed = Mathf.MoveTowards(attractSpeed, maxAttractSpeed, acceleration * Time.deltaTime);
            transform.position += attractSpeed * Time.deltaTime * dir.normalized;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (consumed) return;
        if (!other.CompareTag("Player")) return;

        consumed = true;
        if (triggerCollider != null) triggerCollider.enabled = false;

        PlayerLevel playerLevel = other.GetComponent<PlayerLevel>();
        if (playerLevel != null)
        {
            playerLevel.IncreaseXP(xpValue);
        }
        Destroy(gameObject);
    }

    // Le script gère l'attraction des orbes d'xp lors de la prise d'un magnet + l'augmentation du 
    // niveau lors du trigger enter
    
    void OnEnable()
    {
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.Magnet, AttractAllXPOrbs);
    }

    void OnDisable()
    {
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.Magnet, AttractAllXPOrbs);
    }

    public void AttractAllXPOrbs()
    {
        if (player == null) 
        {
            player = GameManager.Instance.player;
            center = player.centerPoint;
        }
        isAttracted = true;
    }

    public int CurrentXP
    {
        get { return xpValue; }
    }

    private void CacheRuntimeMaterials()
    {
        int n = renderers != null ? renderers.Length : 0;
        runtimeMaterials = new Material[n];
        originalBase = new Color[n];
        transparentRenderer = new bool[n];

        for (int i = 0; i < n; i++)
        {
            Renderer r = renderers[i];
            if (r == null || r.sharedMaterial == null) continue;

            Material mat = new Material(r.sharedMaterial);
            r.material = mat;
            runtimeMaterials[i] = mat;

            Color baseCol = Color.white;
            if (mat.HasProperty(BaseColorProp)) baseCol = mat.GetColor(BaseColorProp);
            else if (mat.HasProperty(ColorProp)) baseCol = mat.GetColor(ColorProp);

            originalBase[i] = baseCol;
            transparentRenderer[i] = mat.renderQueue >= 3000 || baseCol.a <= 0.01f;

            if (mat.HasProperty(EmissionProp))
            {
                mat.DisableKeyword("_EMISSION");
                mat.SetColor(EmissionProp, Color.black);
            }
        }
    }

    public void SetXP(int value)
    {
        xpValue = Mathf.Max(1, value);
        UpdateColor();
    }

    private void UpdateColor()
    {
        if (runtimeMaterials == null || xpGradient == null || originalBase == null) return;

        float clampedXp = Mathf.Clamp(xpValue, minXpForGradient, maxXpForGradient);
        float t = Mathf.InverseLerp(minXpForGradient, maxXpForGradient, clampedXp);
        Color tint = xpGradient.Evaluate(t);

        Color.RGBToHSV(tint, out float hue, out float sat, out float val);

        for (int i = 0; i < runtimeMaterials.Length; i++)
        {
            Material mat = runtimeMaterials[i];
            if (mat == null) continue;

            Color filtered;

            if (i == exactGradientRendererIndex)
            {
                filtered = tint;
            }
            else
            {
                float h = Mathf.Repeat(hue + otherHueOffset, 1f);
                float s = Mathf.Clamp01(sat + otherSatOffset);
                float v = Mathf.Clamp01(val + otherValOffset);

                Color offsetColor = Color.HSVToRGB(h, s, v);
                filtered = Color.Lerp(originalBase[i], offsetColor, tintStrength);
            }

            if (transparentRenderer[i])
                filtered.a = Mathf.Max(originalBase[i].a, otherMinAlpha);
            else
                filtered.a = originalBase[i].a;
            
            if (mat.HasProperty(EmissionProp))
            {
                Color emission = filtered * 4f; // 0.5 = force, ajuste selon ton besoin
                emission.a = 1f;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor(EmissionProp, emission);
            }
            if (mat.HasProperty(BaseColorProp)) mat.SetColor(BaseColorProp, filtered);
            if (mat.HasProperty(ColorProp)) mat.SetColor(ColorProp, filtered);
        }
    }
}

