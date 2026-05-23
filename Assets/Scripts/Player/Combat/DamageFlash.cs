using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class DamageFlash : MonoBehaviour
{
    [SerializeField] Volume volume;
    [SerializeField] float flashIntensity = 0.5f;
    [SerializeField] float fadeSpeed = 4f;
    [SerializeField] Color flashColor = Color.red;
    [SerializeField] float lowHealthThreshold = 0.1f;
    [SerializeField] float pulseSpeed = 2f;

    private Vignette vignette;
    private Color originalColor;
    private float originalIntensity = 0f;
    private Coroutine pulseCoroutine;
    private Coroutine tempFlashCoroutine;
    private Coroutine restoreCoroutine;
    private bool lowHealthActive = false;
    private bool isDead = false;

    void Awake()
    {
        if (volume != null && volume.profile.TryGet(out Vignette v))
        {
            vignette = v;
            originalColor = vignette.color.value;
            originalIntensity = vignette.intensity.value;
        }
    }

    void OnEnable()
    {
        PlayerHealth.OnPlayerDamaged += OnPlayerDamaged;
        PlayerHealth.OnPlayerDeath += HandlePlayerDeath; 
        if (PlayerHealth.Instance != null)
        {
            float ratio = PlayerHealth.Instance.maxHealth > 0f ? PlayerHealth.Instance.currentHealth / PlayerHealth.Instance.maxHealth : 0f;
            SetLowHealthState(ratio <= lowHealthThreshold);
        }
    }

    void OnDisable()
    {
        PlayerHealth.OnPlayerDamaged -= OnPlayerDamaged;
        PlayerHealth.OnPlayerDeath -= HandlePlayerDeath; 
    }

    private void HandlePlayerDeath()
    {
        isDead = true;

        if (pulseCoroutine != null) StopCoroutine(pulseCoroutine);
        if (tempFlashCoroutine != null) StopCoroutine(tempFlashCoroutine);
        if (restoreCoroutine != null) StopCoroutine(restoreCoroutine);
        StartCoroutine(RestoreRoutine());
    }

    void Update()
    {
        if (isDead || PlayerHealth.Instance == null) return;
        float ratio = PlayerHealth.Instance.maxHealth > 0f ? PlayerHealth.Instance.currentHealth / PlayerHealth.Instance.maxHealth : 0f;
        SetLowHealthState(ratio <= lowHealthThreshold);
    }

    private void OnPlayerDamaged(Transform attacker)
    {
        if (isDead || PlayerHealth.Instance == null) return;
        float ratio = PlayerHealth.Instance.maxHealth > 0f ? PlayerHealth.Instance.currentHealth / PlayerHealth.Instance.maxHealth : 0f;
        SetLowHealthState(ratio <= lowHealthThreshold);
    }

    private void SetLowHealthState(bool active)
    {
        if (vignette == null) return;
        if (active == lowHealthActive) return;
        lowHealthActive = active;

        if (active)
        {
            if (tempFlashCoroutine != null)
            {
                StopCoroutine(tempFlashCoroutine);
                tempFlashCoroutine = null;
            }
            if (restoreCoroutine != null)
            {
                StopCoroutine(restoreCoroutine);
                restoreCoroutine = null;
            }
            if (pulseCoroutine != null) StopCoroutine(pulseCoroutine);
            pulseCoroutine = StartCoroutine(LowHealthPulse());
        }
        else
        {
            if (pulseCoroutine != null)
            {
                StopCoroutine(pulseCoroutine);
                pulseCoroutine = null;
            }
            if (restoreCoroutine != null) StopCoroutine(restoreCoroutine);
            restoreCoroutine = StartCoroutine(RestoreRoutine());
        }
    }

    IEnumerator LowHealthPulse()
    {
        vignette.color.value = flashColor;
        float elapsed = 0f;
        while (true)
        {
            elapsed += Time.deltaTime;
            float ping = Mathf.PingPong(elapsed * pulseSpeed, flashIntensity);
            vignette.intensity.value = Mathf.Clamp01(originalIntensity + ping);
            yield return null;
        }
    }

    IEnumerator RestoreRoutine()
    {
        while (Mathf.Abs(vignette.intensity.value - originalIntensity) > 0.001f)
        {
            vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, originalIntensity, fadeSpeed * Time.deltaTime);
            yield return null;
        }
        vignette.intensity.value = originalIntensity;
        vignette.color.value = originalColor;
        restoreCoroutine = null;
    }

    public void Flash()
    {
        if (isDead || vignette == null || lowHealthActive) return;
        if (tempFlashCoroutine != null) StopCoroutine(tempFlashCoroutine);
        tempFlashCoroutine = StartCoroutine(TempFlashRoutine());
    }

    IEnumerator TempFlashRoutine()
    {
        float target = Mathf.Clamp01(originalIntensity + flashIntensity);
        vignette.color.value = flashColor;
        vignette.intensity.value = target;
        while (Mathf.Abs(vignette.intensity.value - originalIntensity) > 0.001f)
        {
            vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, originalIntensity, fadeSpeed * Time.deltaTime);
            yield return null;
        }
        vignette.intensity.value = originalIntensity;
        vignette.color.value = originalColor;
        tempFlashCoroutine = null;
    }
}