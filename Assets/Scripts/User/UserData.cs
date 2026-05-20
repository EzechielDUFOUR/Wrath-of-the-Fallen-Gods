using UnityEngine;

[CreateAssetMenu(fileName = "UserData", menuName = "Scriptable Objects/Data/UserData")]
public class UserData : ScriptableObject
{
    // [Header("Speedrun")]
    // float time;   -> On store le time quand on tue le boss

    [Header("Endless")]
    public float killAmount;

    [Header("Records")]
    public float bestKillAmount;
    // public float bestTime;

    [Header("Username")]
    public string username;
}
