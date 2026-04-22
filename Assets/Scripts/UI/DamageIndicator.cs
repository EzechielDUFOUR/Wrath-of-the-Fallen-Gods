using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class DamageIndicator : MonoBehaviour
{
    [SerializeField] private float moveDistance = 2f;
    [SerializeField] private float duration = 1f;

    [Header("Spawn Random")]
    [SerializeField] private float spawnJitterX = 0.15f;
    [SerializeField] private float spawnJitterY = 0.12f;
    [SerializeField] private float spawnJitterDepth = 0.06f;
    [SerializeField] private float sideDrift = 0.18f;
    [SerializeField] private float rollJitter = 10f;
    [SerializeField] private Vector2 durationRandom = new Vector2(-0.12f, 0.12f);
    [SerializeField] private Vector2 moveDistanceRandom = new Vector2(-0.25f, 0.35f);
    [SerializeField] private Vector2 finalScaleRandom = new Vector2(0.058f, 0.072f);

    // enemy
    [SerializeField] private Color normalColor = Color.white, critColor = Color.yellow;

    // player
    [SerializeField] private Color playerHealColor = Color.green, playerDamageColor = Color.red;

    private Camera cam;
    private TextMeshProUGUI textMesh;
    private float randomRoll;

    void Awake()
    {
        cam = Camera.main;
        textMesh = GetComponent<TextMeshProUGUI>();
    }

    void LateUpdate()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        Vector3 lookDir = transform.position - cam.transform.position;
        if (lookDir.sqrMagnitude > 0.0001f)
        {
            Quaternion faceCam = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
            transform.rotation = faceCam * Quaternion.Euler(0f, 0f, randomRoll);
        }
    }

    public void Setup(float damage, bool isCritical, bool isPlayer)
    {
        if (textMesh == null) textMesh = GetComponent<TextMeshProUGUI>();
        if (cam == null) cam = Camera.main;

        textMesh.text = Mathf.RoundToInt(damage).ToString();
        if (!isCritical && !isPlayer) textMesh.color = normalColor;
        else if (isCritical) textMesh.color = critColor;
        else textMesh.color = playerDamageColor;

        float finalDuration = Mathf.Max(0.12f, duration + Random.Range(durationRandom.x, durationRandom.y));
        float finalDistance = Mathf.Max(0.2f, moveDistance + Random.Range(moveDistanceRandom.x, moveDistanceRandom.y));

        randomRoll = Random.Range(-rollJitter, rollJitter);

        Vector3 jitter = Vector3.up * Random.Range(-spawnJitterY, spawnJitterY);
        if (cam != null)
        {
            jitter += cam.transform.right * Random.Range(-spawnJitterX, spawnJitterX);
            jitter += cam.transform.forward * Random.Range(-spawnJitterDepth, spawnJitterDepth);
        }

        transform.position += jitter;

        Vector3 targetPos = transform.position + Vector3.up * finalDistance;
        if (cam != null)
            targetPos += cam.transform.right * Random.Range(-sideDrift, sideDrift);

        transform.DOMove(targetPos, finalDuration).SetEase(Ease.OutCubic);

        textMesh.alpha = 1f;
        textMesh.DOFade(0f, finalDuration)
            .SetEase(Ease.InQuad)
            .OnComplete(() => Destroy(gameObject));

        float endScale = Random.Range(finalScaleRandom.x, finalScaleRandom.y);
        float popScale = endScale * (isCritical ? 1.22f : 1.12f);

        transform.localScale = Vector3.zero;
        DOTween.Sequence()
            .Append(transform.DOScale(popScale, 0.08f).SetEase(Ease.OutBack))
            .Append(transform.DOScale(endScale, 0.1f).SetEase(Ease.OutQuad));

        if (isCritical)
            transform.DOPunchScale(Vector3.one * 0.05f, 0.12f, 8, 0.5f);
    }
}