using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Scriptable Objects/CharacterData")]
public class CharacterData : ScriptableObject
{
    public string charcterName;

    [Header("Health")]
    public float maxHealth;
    public float regenerationAmount;

    [Header("Movement")]
    public float moveSpeed;
    public float jumpForce;

}
