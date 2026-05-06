using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/Tables/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public GameObject prefab;
}
