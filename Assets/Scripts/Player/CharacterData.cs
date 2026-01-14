using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Scriptable Objects/CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("Health")]
    public float maxHealth;

    [Header("Movement")]
    public float moveSpeed;
    public float jumpForce;

}
