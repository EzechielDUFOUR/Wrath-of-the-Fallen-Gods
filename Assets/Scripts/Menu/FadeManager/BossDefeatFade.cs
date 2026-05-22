using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Image))]
public class BossDefeatFade : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 0.75f;
    [SerializeField] private float startAlpha = 0f;
    [SerializeField] private float endAlpha = 1f;
    [SerializeField] private CanvasGroup buttonsCanvasGroup;
    [SerializeField] private float buttonsFadeDuration = 0.5f;

    private Image fadeImage;
    private Coroutine fadeRoutine;
    private CanvasGroup[] resolvedButtonCanvasGroups;

    [Header("Gradient")]
    [SerializeField] private bool useGradient = true;
    [SerializeField] private Color topGradientColor = Color.yellow;
    [SerializeField] private Color bottomGradientColor = Color.white;
    [SerializeField, Range(2, 1024)] private int gradientHeight = 256;

    [SerializeField, Range(0f, 1f)] private float topSolidPercent = 0.15f;
    [SerializeField, Range(0f, 1f)] private float blendRangePercent = 0.15f;

    private Texture2D gradientTexture;
    private Sprite gradientSprite;

    // track last values so we can regenerate at runtime when inspector values change
    private int lastGradientHeight = -1;
    private Color lastTopGradientColor = Color.clear;
    private Color lastBottomGradientColor = Color.clear;
    private bool lastUseGradient = false;
    private float lastTopSolidPercent = -1f;
    private float lastBlendRangePercent = -1f;

    void Awake()
    {
        fadeImage = GetComponent<Image>();
        ConfigureFullScreenOverlay();
        ResolveButtonCanvasGroups();
        SetAlpha(startAlpha);
    }

    void OnEnable()
    {
        if (fadeImage == null)
        {
            fadeImage = GetComponent<Image>();
            ConfigureFullScreenOverlay();
        }

        ResolveButtonCanvasGroups();
        SetButtonsAlpha(0f);

        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(FadeToWhite());
    }

    void OnDisable()
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        SetAlpha(startAlpha);
    }

    private IEnumerator FadeToWhite()
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            SetAlpha(Mathf.SmoothStep(startAlpha, endAlpha, t));
            yield return null;
        }

        SetAlpha(endAlpha);

        // Fade in buttons after fade to white completes
        if (resolvedButtonCanvasGroups.Length > 0)
        {
            yield return StartCoroutine(FadeInButtons());
        }

        fadeRoutine = null;
    }

    private IEnumerator FadeToBlack()
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            SetAlpha(Mathf.SmoothStep(endAlpha, startAlpha, t));
            yield return null;
        }

        SetAlpha(startAlpha);
        fadeRoutine = null;
    }

    private IEnumerator FadeInButtons()
    {
        float elapsed = 0f;
        while (elapsed < buttonsFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / buttonsFadeDuration);
            SetButtonsAlpha(Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        SetButtonsAlpha(1f);
    }

    // la fonction en-dessous récupère auto les boutons et les met dans un CanvasGroup sur lequel on peut appliquer le fade des boutons 
    private void ResolveButtonCanvasGroups()
    {
        if (buttonsCanvasGroup != null)
        {
            resolvedButtonCanvasGroups = new[] { buttonsCanvasGroup };
            return;
        }

        Button[] buttons = GetComponentsInChildren<Button>(true);
        List<CanvasGroup> canvasGroups = new List<CanvasGroup>();

        foreach (Button button in buttons)
        {
            if (button == null)
            {
                continue;
            }

            CanvasGroup canvasGroup = button.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = button.gameObject.AddComponent<CanvasGroup>();
            }

            if (!canvasGroups.Contains(canvasGroup))
            {
                canvasGroups.Add(canvasGroup);
            }
        }

        resolvedButtonCanvasGroups = canvasGroups.ToArray();
    }

    private void SetButtonsAlpha(float alpha)
    {
        if (resolvedButtonCanvasGroups == null)
        {
            return;
        }

        foreach (CanvasGroup canvasGroup in resolvedButtonCanvasGroups)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = alpha;
            }
        }
    }

    private void ConfigureFullScreenOverlay()
    {
        if (fadeImage == null)
        {
            return;
        }

        fadeImage.raycastTarget = false;

        if (useGradient)
        {
            Sprite gradient = CreateVerticalGradientSprite(topGradientColor, bottomGradientColor, gradientHeight, topSolidPercent, blendRangePercent);
            fadeImage.sprite = gradient;
            fadeImage.type = Image.Type.Simple;
            fadeImage.preserveAspect = false;
            fadeImage.color = Color.white;
        }
        else
        {
            if (fadeImage.sprite != null)
            {
                fadeImage.sprite = null;
            }
            fadeImage.type = Image.Type.Simple;
            fadeImage.color = bottomGradientColor;
        }

        RectTransform rectTransform = transform as RectTransform;
        if (rectTransform != null)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }
    }

    private void SetAlpha(float alpha)
    {
        if (fadeImage == null)
        {
            return;
        }

        Color color = fadeImage.color;
        color.r = 1f;
        color.g = 1f;
        color.b = 1f;
        color.a = alpha;
        fadeImage.color = color;
    }

    private Sprite CreateVerticalGradientSprite(Color topColor, Color bottomColor, int height = 128, float topSolidPercent = 0.15f, float blendRangePercent = 0.15f)
    {
        int width = 1;
        height = Mathf.Max(2, height);

        // Clean up previous generated resources if any
        bool isPlaying = Application.isPlaying;
        if (gradientSprite != null)
        {
            if (fadeImage != null && fadeImage.sprite == gradientSprite)
            {
                fadeImage.sprite = null;
            }
            if (isPlaying)
            {
                Destroy(gradientSprite);
            }
            else
            {
                DestroyImmediate(gradientSprite);
            }
            gradientSprite = null;
        }

        if (gradientTexture != null)
        {
            if (isPlaying)
            {
                Destroy(gradientTexture);
            }
            else
            {
                DestroyImmediate(gradientTexture);
            }
            gradientTexture = null;
        }

        // Clamp input parameters
        topSolidPercent = Mathf.Clamp01(topSolidPercent);
        blendRangePercent = Mathf.Clamp01(blendRangePercent);
        if (topSolidPercent + blendRangePercent > 1f)
        {
            blendRangePercent = Mathf.Max(0f, 1f - topSolidPercent);
        }

        float topStartUv = 1f - topSolidPercent; // uv >= topStartUv => topColor
        float blendStart = topStartUv - blendRangePercent; // uv <= blendStart => bottomColor

        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < height; y++)
        {
            float uv = (float)y / (height - 1); // 0 bottom, 1 top
            Color c;
            if (uv >= topStartUv)
            {
                c = topColor;
            }
            else if (uv <= blendStart)
            {
                c = bottomColor;
            }
            else
            {
                float t = Mathf.InverseLerp(blendStart, topStartUv, uv);
                c = Color.Lerp(bottomColor, topColor, t);
            }
            tex.SetPixel(0, y, c);
        }
        tex.Apply();
        tex.hideFlags = HideFlags.DontSave;

        Rect rect = new Rect(0, 0, width, height);
        Vector2 pivot = new Vector2(0.5f, 0.5f);

        gradientTexture = tex;
        gradientSprite = Sprite.Create(tex, rect, pivot, 1f);
        gradientSprite.hideFlags = HideFlags.DontSave;

        return gradientSprite;
    }

    private void OnValidate()
    {
        // Regenerate gradient in the editor when properties change
        if (!useGradient)
        {
            if (fadeImage == null) fadeImage = GetComponent<Image>();
            if (fadeImage != null)
            {
                fadeImage.sprite = null;
                fadeImage.color = bottomGradientColor;
            }
            return;
        }

        if (!Application.isPlaying)
        {
            if (fadeImage == null) fadeImage = GetComponent<Image>();
            Sprite s = CreateVerticalGradientSprite(topGradientColor, bottomGradientColor, gradientHeight, topSolidPercent, blendRangePercent);
            if (fadeImage != null)
            {
                fadeImage.sprite = s;
                fadeImage.type = Image.Type.Simple;
                fadeImage.preserveAspect = false;
                fadeImage.color = Color.white;
            }
        }
    }

    private void OnDestroy()
    {
        if (gradientSprite != null)
        {
            Destroy(gradientSprite);
            gradientSprite = null;
        }

        if (gradientTexture != null)
        {
            Destroy(gradientTexture);
            gradientTexture = null;
        }
    }

    private void Update()
    {
        // Detect runtime inspector changes and regenerate gradient if needed
        if (lastGradientHeight != gradientHeight || lastTopGradientColor != topGradientColor || lastBottomGradientColor != bottomGradientColor || lastUseGradient != useGradient || lastTopSolidPercent != topSolidPercent || lastBlendRangePercent != blendRangePercent)
        {
            lastGradientHeight = gradientHeight;
            lastTopGradientColor = topGradientColor;
            lastBottomGradientColor = bottomGradientColor;
            lastUseGradient = useGradient;
            lastTopSolidPercent = topSolidPercent;
            lastBlendRangePercent = blendRangePercent;

            if (fadeImage == null) fadeImage = GetComponent<Image>();

            if (useGradient)
            {
                Sprite s = CreateVerticalGradientSprite(topGradientColor, bottomGradientColor, gradientHeight, topSolidPercent, blendRangePercent);
                if (fadeImage != null)
                {
                    fadeImage.sprite = s;
                    fadeImage.type = Image.Type.Simple;
                    fadeImage.preserveAspect = false;
                    fadeImage.color = Color.white;
                }
            }
            else
            {
                if (fadeImage != null)
                {
                    fadeImage.sprite = null;
                    fadeImage.color = bottomGradientColor;
                }
            }
        }
    }

    public void TriggerFade()
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        ResolveButtonCanvasGroups();
        SetButtonsAlpha(0f);

        fadeRoutine = StartCoroutine(FadeToWhite());
    }

    public void RestartGame()
    {
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.ChangeState(GameEvents.GameState.Gameplay);        
        }
    }

    public void ReturnToMenu()
    {
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.ChangeState(GameEvents.GameState.Menu);
        }
    }
}
