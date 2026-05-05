using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UI;

public class RotateStatue : MonoBehaviour
{
    [SerializeField] private Transform centerPoint;
    [SerializeField] private List<Transform> Statues;
    [SerializeField] private float duration = 1f;
    [SerializeField] private GameData data;
    [SerializeField] private float spacing = 10f;
    public Button prevButton, nextButton, selectButton;


    private int currentIndex = 0;
    private bool isAnimating = false;

    void Awake()
    {
        if (Statues == null || Statues.Count == 0) return;
        float centerX = (centerPoint != null) ? centerPoint.localPosition.x : 0f;
        for (int i = 0; i < Statues.Count; i++)
        {
            if (Statues[i] == null) continue;
            float posX = centerX - spacing * i;
            SetStatuePos(Statues[i], posX);
        }
        FindObjectOfType<GestionTiroir>().ChangerVase(currentIndex);
    }

    public void MoveStatue(int sens)
    {
        if (Statues == null || Statues.Count == 0) return;
        if (centerPoint == null) { Debug.LogWarning("RotateStatue: centerPoint not set."); return; }
        if (sens == 0) return;
        if (isAnimating) return;

        int count = Statues.Count;
        int nextIndex = WrapIndex(currentIndex + sens, count);
        float centerX = centerPoint.localPosition.x;

        FindObjectOfType<GestionTiroir>().ChangerVase(nextIndex);

        isAnimating = true;
        SetButtonsInteractable(false);

        var seq = DOTween.Sequence();

        Transform curr = Statues[currentIndex];
        if (curr != null)
        {
            DOTween.Kill(curr);
            float targetXCurrent = centerX + sens * spacing;
            seq.Join(curr.DOLocalMoveX(targetXCurrent, duration).SetEase(Ease.InOutCubic));
        }

        Transform next = Statues[nextIndex];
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
            });
            seq.Play();
        }
        else
        {
            isAnimating = false;
            currentIndex = nextIndex;
            SetButtonsInteractable(true);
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
        var divinity = Statues[currentIndex].GetComponent<DivinitySetter>();
        data.selectedDivinity = divinity.divinity;
    }
}