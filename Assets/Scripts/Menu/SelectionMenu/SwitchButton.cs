using UnityEngine;
using UnityEngine.UI;

public class SwitchButton : MonoBehaviour
{
    private Button button;
    [SerializeField] private Transform center;
    [SerializeField] private int sens = 1;

    void Awake()
    {
        button = GetComponent<Button>();
        var rotateStatue = center.GetComponent<RotateStatue>();
        if (button == null || rotateStatue == null) return;
        button.onClick.AddListener(() => rotateStatue.MoveStatue(sens));
    }
}
