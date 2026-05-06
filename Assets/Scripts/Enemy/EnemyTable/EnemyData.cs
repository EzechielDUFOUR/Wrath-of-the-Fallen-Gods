using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/Data/EnemyData")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public GameObject enemyPrefab;

    [Header("Movement")]
    public float enemyVelocity;
    
    [Header("Attack")]
    public float enemyDamage;
    public float enemyMaxHealth;

    [Header("Loot")]
    public DropTable dropTable;
    
    // Probabilité de spawn gérée dans la mobtable
}
