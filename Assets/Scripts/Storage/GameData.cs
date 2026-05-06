using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Scriptable Objects/Data/GameData")]
public class GameData : ScriptableObject
{
    public DivinityData selectedDivinity;
    public Transform selectedWeapon;
}
