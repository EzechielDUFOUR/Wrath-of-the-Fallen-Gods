using UnityEngine;

public class LootManager : MonoBehaviour
{
    [SerializeField] private float lootDropRange = 1.5f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float itemHeight = 1.5f;
    public static LootManager Instance {get; private set; }
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    public void InstantiateLoot(DropTable dropTable, Transform lootParent, Transform spawn)
    {
        float raycastDistance = 30f;
        
        for(int i = 0; i < dropTable.dropResult.Count; i++)
        {
            for(int j = 0; j < dropTable.dropResult[i].amount; j++)
            {
                Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(0, lootDropRange);
                Vector3 position = spawn.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
                RaycastHit hit;
                if (Physics.Raycast(position + Vector3.up * lootDropRange, Vector3.down, out hit, raycastDistance, groundMask)) // On projette le raycast et on cherche une collision entre celui ci et le terrain
                {
                    position.y = hit.point.y;
                }
                GameObject lootObj = Instantiate(dropTable.dropResult[i].entry.itemRef.prefab, position, dropTable.dropResult[i].entry.itemRef.prefab.transform.rotation, lootParent);

                // Décale l'objet pour qu'il soit posé sur le sol, avec un décalage de hauteur
                lootObj.transform.position += Vector3.up * itemHeight;
            }
        }
    }
}
