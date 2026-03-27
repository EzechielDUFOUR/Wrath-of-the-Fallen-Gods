using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Scriptable Objects/GameData")]
public class GameData : ScriptableObject
{
    public DivinityData selectedDivinity;
    public DivinityData selectedWeapon;
}
