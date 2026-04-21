using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class DamageIndicator : MonoBehaviour
{
    [SerializeField] private float moveDistance = 2f;
    [SerializeField] private float duration = 1f;
    // enemy
    [SerializeField] private Color normalColor = Color.white, critColor = Color.yellow; 

    // player
    [SerializeField] private Color playerHealColor = Color.green, playerDamageColor = Color.red;

    private Camera cam;
    void Awake()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        if (cam == null) return;

        // Toujours orienté vers la caméra
        Vector3 lookDir = transform.position - cam.transform.position;
        if (lookDir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
    }

    public void Setup(float damage, bool isCritical, bool isPlayer)
    {
        // 1. Mise à jour du texte
        var textMesh = GetComponent<TextMeshProUGUI>();
        textMesh.text = Mathf.RoundToInt(damage).ToString();
        if (!isCritical && !isPlayer) textMesh.color = normalColor;
        else if(isCritical) textMesh.color = critColor;
        else if(isPlayer) textMesh.color = playerDamageColor;

        transform.DOMoveY(transform.position.y + moveDistance, duration)
            .SetEase(Ease.OutQuad); 

        textMesh.DOFade(0, duration)
            .SetEase(Ease.InQuint)
            .OnComplete(() => {
                Destroy(gameObject);
            });
            
        transform.localScale = Vector3.zero;
        transform.DOScale(0.072f, 0.1f).OnComplete(() => transform.DOScale(0.064f, 0.1f));
    }
}

