using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.VFX;
using TMPro;

public class ChangeSelectedStatue : MonoBehaviour
{
    [SerializeField] private Transform centerPoint;
    [SerializeField] private List<Transform> statues;
    [SerializeField] private float duration = 1f;
    [SerializeField] private GameData data;
    [SerializeField] private float spacing = 10f;
    [SerializeField] private List<VisualEffect> vfxs;
    [SerializeField] private List<ParticleSystem> lights;
    [SerializeField] private GestionTiroir gestionTiroir;

    [Header("UI Information")]
    [SerializeField] private TMP_Text infoText;

    public Button prevButton, nextButton, selectButton;

    private int currentIndex = 0;
    private bool isAnimating = false;

    void Awake()
    {
        if (statues == null || statues.Count == 0) return;
        
        if (gestionTiroir == null)
            gestionTiroir = FindAnyObjectByType<GestionTiroir>();

        float centerX = (centerPoint != null) ? centerPoint.localPosition.x : 0f;
        for (int i = 0; i < statues.Count; i++)
        {
            if (statues[i] == null) continue;
            float posX = centerX - spacing * i;
            SetStatuePos(statues[i], posX);
        }

        if (gestionTiroir != null)
            gestionTiroir.ChangerVase(currentIndex);

        UpdateInfoText(statues[currentIndex]);
    }

    public void MoveStatue(int sens)
    {
        if (statues == null || statues.Count == 0) return;
        if (centerPoint == null) { Debug.LogWarning("ChangeSelectedStatue: centerPoint not set."); return; }
        if (sens == 0) return;
        if (isAnimating) return;

        int count = statues.Count;
        int nextIndex = WrapIndex(currentIndex + sens, count);
        float centerX = centerPoint.localPosition.x;

        if (gestionTiroir != null)
            gestionTiroir.ChangerVase(nextIndex);

        UpdateInfoText(statues[nextIndex]);

        isAnimating = true;
        SetButtonsInteractable(false);

        StopVfxAndLights();

        var seq = DOTween.Sequence();

        Transform curr = statues[currentIndex];
        if (curr != null)
        {
            DOTween.Kill(curr);
            float targetXCurrent = centerX + sens * spacing;
            seq.Join(curr.DOLocalMoveX(targetXCurrent, duration).SetEase(Ease.InOutCubic));
        }

        Transform next = statues[nextIndex];
        if (next != null)
        {
            DOTween.Kill(next);
            float startX = centerX - sens * spacing;
            SetStatuePos(next, startX);
            seq.Join(next.DOLocalMoveX(centerX, duration).SetEase(Ease.InOutCubic));
        }

        if (seq.Duration() > 0f)
        {
            seq.OnComplete(() =>
            {
                isAnimating = false;
                currentIndex = nextIndex;
                SetButtonsInteractable(true);
                ResumeVfxAndLights(next);
            });
            seq.Play();
        }
        else
        {
            isAnimating = false;
            currentIndex = nextIndex;
            SetButtonsInteractable(true);
            ResumeVfxAndLights(next);
        }
    }

    private void StopVfxAndLights()
    {
        if (vfxs != null)
        {
            foreach (var vfx in vfxs)
                if (vfx != null) vfx.Stop();
        }

        if (lights != null)
        {
            foreach (var light in lights)
            {
                if (light == null) continue;
                var l = light.lights;
                l.enabled = false;
            }
        }
    }

    private void ResumeVfxAndLights(Transform next)
    {
        if (next == null) return;
        var setter = next.GetComponent<DivinitySetter>();
        if (setter == null) return;

        Color targetColor = setter.divinity.divinityColor;

        if (vfxs != null)
        {
            foreach (var vfx in vfxs)
            {
                if (vfx == null) continue;
                vfx.SetVector4("Color", targetColor * 4);
                vfx.Play();
            }
        }

        if (lights != null)
        {
            foreach (var light in lights)
            {
                if (light == null) continue;
                var main = light.main;
                main.startColor = targetColor;

                var l = light.lights;
                l.enabled = true;

                light.Clear();
                light.Play();
            }
        }
    }

    private int WrapIndex(int i, int count)
    {
        if (count == 0) return 0;
        i %= count;
        if (i < 0) i += count;
        return i;
    }

    private void SetStatuePos(Transform statue, float posX)
    {
        if (statue == null) return;
        Vector3 lp = statue.localPosition;
        statue.localPosition = new Vector3(posX, lp.y, lp.z);
    }

    private void SetButtonsInteractable(bool value)
    {
        if (prevButton != null) prevButton.interactable = value;
        if (nextButton != null) nextButton.interactable = value;
        if (selectButton != null) selectButton.interactable = value;
    }

    public void ConfirmSelection()
    {
        var divinity = statues[currentIndex].GetComponent<DivinitySetter>();
        data.selectedDivinity = divinity.divinity;
    }

    private void UpdateInfoText(Transform statueTransform)
    {
        if (infoText == null || statueTransform == null) return;
        var setter = statueTransform.GetComponent<DivinitySetter>();
        if (setter != null && setter.divinity != null)
        {
            var d = setter.divinity;
            string hexColor = ColorUtility.ToHtmlStringRGB(d.divinityColor);
            
            string formattedText = $"<color=#{hexColor}><size=120%>{d.divinityName}</size></color>\n";

            if (!string.IsNullOrEmpty(d.divinityApplication))
            {
                formattedText += $"<color=#{hexColor}><size=90%><i>{d.divinityApplication}</i></size></color>\n\n";
            }
            else
            {
                formattedText += "\n";
            }

            string desc = d.divinityDescription;
            if (!string.IsNullOrEmpty(desc))
            {
                // Remplacement des mots-clés par les valeurs du ScriptableObject sans forcer la couleur ici
                desc = desc.Replace("{bonusValue}", d.bonusValue.ToString());
                desc = desc.Replace("{malusValue}", d.malusValue.ToString());
                desc = desc.Replace("{levelUpgradeValue}", d.levelUpgradeValue.ToString());

                // Remplacement des temps via l'ability si elle est associée
                if (d.ability != null)
                {
                    desc = desc.Replace("{cooldown}", d.ability.cooldown.ToString());
                    desc = desc.Replace("{duration}", d.ability.duration.ToString());
                }
            }

            formattedText += $"<size=80%>{desc}</size>";
            
            infoText.text = formattedText;
        }
    }
}