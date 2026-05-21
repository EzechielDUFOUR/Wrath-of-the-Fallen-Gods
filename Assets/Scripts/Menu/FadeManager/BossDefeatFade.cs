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

        fadeImage.color = Color.white;
        fadeImage.raycastTarget = false;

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
