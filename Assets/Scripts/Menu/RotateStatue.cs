using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

public class RotateStatue : MonoBehaviour
{
    [SerializeField] private Transform centerPoint;
    [SerializeField] private List<Transform> Statues;
    [SerializeField] private float duration = 2f;
    [SerializeField] private float spacing = 15f;

    private int currentIndex = 0;
    private bool isAnimating = false;
    private int pendingTweens = 0;
    private int animDirection = 0;
    private int animFromIndex = -1;
    private int animToIndex = -1;
    private float moveSpeed = 0f;

    void Awake()
    {
        if (Statues == null || Statues.Count == 0) return;
        float centerX = (centerPoint != null) ? centerPoint.localPosition.x : 0f;
        moveSpeed = spacing / Mathf.Max(0.0001f, duration);
        for (int i = 0; i < Statues.Count; i++)
        {
            if (Statues[i] == null) continue;
            float posX = centerX - spacing * i;
            SetStatuePos(Statues[i], posX);
        }
    }

    private float GetDurationForDistance(float startX, float endX)
    {
        if (moveSpeed <= 0f) moveSpeed = spacing / Mathf.Max(0.0001f, duration);
        float dist = Mathf.Abs(endX - startX);
        return dist / moveSpeed;
    }

    public void MoveStatue(int sens)
    {
        if (Statues == null || Statues.Count == 0) return;
        if (centerPoint == null) { Debug.LogWarning("RotateStatue: centerPoint not set."); return; }
        if (sens == 0) return;

        int count = Statues.Count;
        int nextIndex = WrapIndex(currentIndex + sens, count);

        float centerX = centerPoint.localPosition.x;

        // If not animating, start normal animation
        if (!isAnimating)
        {
            isAnimating = true;
            animDirection = sens;
            pendingTweens = 0;
            animFromIndex = currentIndex;
            animToIndex = nextIndex;

            // Move current outwards
            Transform curr = Statues[currentIndex];
            if (curr != null)
            {
                DOTween.Kill(curr);
                float targetXCurrent = centerX + sens * spacing;
                float startXC = curr.localPosition.x;
                float durC = GetDurationForDistance(startXC, targetXCurrent);
                pendingTweens++;
                curr.DOLocalMoveX(targetXCurrent, durC).SetEase(Ease.Linear).OnComplete(() =>
                {
                    pendingTweens--;
                    if (pendingTweens == 0)
                    {
                        isAnimating = false;
                        currentIndex = nextIndex;
                        animFromIndex = animToIndex = -1;
                    }
                });
            }

            // Prepare next: place at opposite side then move to center
            Transform next = Statues[nextIndex];
            if (next != null)
            {
                DOTween.Kill(next);
                float startX = centerX - animDirection * spacing;
                SetStatuePos(next, startX);
                float startXN = next.localPosition.x;
                float durN = GetDurationForDistance(startXN, centerX);
                pendingTweens++;
                next.DOLocalMoveX(centerX, durN).SetEase(Ease.Linear).OnComplete(() =>
                {
                    pendingTweens--;
                    if (pendingTweens == 0)
                    {
                        isAnimating = false;
                        currentIndex = nextIndex;
                        animFromIndex = animToIndex = -1;
                    }
                });
            }

            if (pendingTweens == 0)
            {
                isAnimating = false;
                currentIndex = nextIndex;
            }

            return;
        }

        // If an animation is running:
        // - ignore clicks in the same direction
        // - if opposite direction, reverse by returning animFrom to center and animTo back to its start
        if (sens == animDirection) return;

        // Reverse: bring the currently-moving-from back to center, and send the currently-moving-to back to its start
        int from = animFromIndex >= 0 ? animFromIndex : currentIndex;
        int to = animToIndex >= 0 ? animToIndex : nextIndex;
        // kill existing tweens on those
        pendingTweens = 0;
        Transform fromT = Statues[from];
        Transform toT = Statues[to];
        if (fromT != null) DOTween.Kill(fromT);
        if (toT != null) DOTween.Kill(toT);

        // animate 'from' back to center
        if (fromT != null)
        {
            float startFrom = fromT.localPosition.x;
            float durFrom = GetDurationForDistance(startFrom, centerX);
            pendingTweens++;
            fromT.DOLocalMoveX(centerX, durFrom).SetEase(Ease.Linear).OnComplete(() =>
            {
                pendingTweens--;
                if (pendingTweens == 0)
                {
                    isAnimating = false;
                    animDirection = 0;
                    animFromIndex = animToIndex = -1;
                    // currentIndex remains unchanged
                }
            });
        }

        // animate 'to' back to its start (where it came from)
        if (toT != null)
        {
            float toStartX = centerX - animDirection * spacing; // animDirection is previous direction
            float startTo = toT.localPosition.x;
            float durTo = GetDurationForDistance(startTo, toStartX);
            pendingTweens++;
            toT.DOLocalMoveX(toStartX, durTo).SetEase(Ease.Linear).OnComplete(() =>
            {
                pendingTweens--;
                if (pendingTweens == 0)
                {
                    isAnimating = false;
                    animDirection = 0;
                    animFromIndex = animToIndex = -1;
                }
            });
        }

        if (pendingTweens == 0)
        {
            isAnimating = false;
            animDirection = 0;
            animFromIndex = animToIndex = -1;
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
}