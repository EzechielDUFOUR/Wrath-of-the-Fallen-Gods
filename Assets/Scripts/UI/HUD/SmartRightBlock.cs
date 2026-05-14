using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Text;

[ExecuteAlways]
[RequireComponent(typeof(TextMeshProUGUI))]
public class SmartRightBlock : MonoBehaviour
{
    private RectTransform rect;
    private RectTransform parentRect;
    private TextMeshProUGUI tmp;
    private LayoutElement layoutElement;

    private bool dirty;
    private bool isUpdating;
    private float lastParentWidth = -1f;
    private string lastText;

    void OnEnable()
    {
        rect = transform as RectTransform;
        parentRect = transform.parent as RectTransform;
        tmp = GetComponent<TextMeshProUGUI>();
        layoutElement = GetComponent<LayoutElement>();
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
        MarkDirty();
    }

    void OnDisable()
    {
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);
    }

    void OnRectTransformDimensionsChange()
    {
        if (isUpdating) return;
        MarkDirty();
    }

    void LateUpdate()
    {
        if (!dirty) return;
        if (tmp != null && tmp.text != lastText) MarkDirty();
        UpdateWidth();
    }

    private void OnTextChanged(Object obj)
    {
        if (obj == tmp) MarkDirty();
    }

    private void MarkDirty()
    {
        dirty = true;
    }

    private void UpdateWidth()
    {
        if (isUpdating || rect == null || parentRect == null || tmp == null) return;

        isUpdating = true;
        dirty = false;

        float parentWidth = Mathf.Max(0f, parentRect.rect.width);
        if (Mathf.Abs(parentWidth - lastParentWidth) < 0.1f && tmp.text == lastText)
        {
            isUpdating = false;
            return;
        }

        lastParentWidth = parentWidth;
        lastText = tmp.text;

        float targetWidth = parentWidth;

        // iterate a few times to converge on the final wrapped first line width
        for (int i = 0; i < 3; i++)
        {
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);
            tmp.ForceMeshUpdate();

            float lineWidth = MeasureFirstLineWidth();
            float nextWidth = Mathf.Min(parentWidth, Mathf.Max(0f, lineWidth));

            if (Mathf.Abs(nextWidth - targetWidth) < 0.1f)
                break;

            targetWidth = nextWidth + 0.01f; // small epsilon to avoid wrap flip-flop
        }

        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);

        if (layoutElement != null)
            layoutElement.preferredWidth = targetWidth;

        rect.anchorMin = new Vector2(1f, rect.anchorMin.y);
        rect.anchorMax = new Vector2(1f, rect.anchorMax.y);
        rect.pivot = new Vector2(1f, rect.pivot.y);
        rect.anchoredPosition = new Vector2(0f, rect.anchoredPosition.y);

        isUpdating = false;
    }

    private float MeasureFirstLineWidth()
    {
        var info = tmp.textInfo;
        if (info == null || info.lineCount == 0) return 0f;

        var line0 = info.lineInfo[0];
        int first = line0.firstCharacterIndex;
        int last = line0.lastCharacterIndex;

        var sb = new StringBuilder();
        for (int i = first; i <= last && i < info.characterCount; i++)
        {
            char c = info.characterInfo[i].character;
            if (c == '\n' || c == '\r') break;
            sb.Append(c);
        }

        string line = sb.ToString().TrimEnd();
        if (line.Length == 0) return 0f;

        return tmp.GetPreferredValues(line, Mathf.Infinity, Mathf.Infinity).x;
    }
}