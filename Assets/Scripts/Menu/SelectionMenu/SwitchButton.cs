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
        var ChangeSelectedStatue = center.GetComponent<ChangeSelectedStatue>();
        if (button == null || ChangeSelectedStatue == null) return;
        button.onClick.AddListener(() => ChangeSelectedStatue.MoveStatue(sens));
    }
}
