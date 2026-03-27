using UnityEngine;
using UnityEngine.UI;

public class ButtonRotateStatue : MonoBehaviour
{
    private Button button;
    [SerializeField] private Transform center;
    [SerializeField] private int sens = 1;

    void Awake()
    {
        button = GetComponent<Button>();
        var rotateStatue = center.GetComponent<RotateStatue>();
        if (button == null) return;
        if (rotateStatue == null)
        {
            Debug.LogWarning("ButtonRotateStatue: RotateStatue is not assigned on " + name);
            return;
        }
        button.onClick.AddListener(() => rotateStatue.MoveStatue(sens));
    }
}
