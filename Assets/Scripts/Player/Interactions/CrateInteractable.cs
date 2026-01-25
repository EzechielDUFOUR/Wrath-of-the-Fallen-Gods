using UnityEngine;

public class CrateInteractable : MonoBehaviour, IInteractable
{
    // Le spawnwer de crate devra instancier dynamiquement crateDropTable, groundMask, lootParent
    
    public DropTable crateDropTable;
    [SerializeField] private float lootDropRange = 1.5f;
    private bool isOpen = false;
    public Transform lootParent;
    public LayerMask groundMask;

    public void Interact()
    {
        if (CanInteract())
        {
            OpenCrate();

            isOpen = true;
        }
    }

    public bool CanInteract() // Si la crate a déjà été ouverte elle n'est plus interactable.
    {
        return !isOpen;
    }

    private void OpenCrate()
    {
        crateDropTable.Roll();
        InstantiateLoot();
        Destroy(gameObject);
        // On roll la droptable de la crate 
    }

    private void InstantiateLoot()
        {
            float raycastDistance = 30f;
            
            for(int i = 0; i < crateDropTable.dropResult.Count; i++)
            {
                for(int j = 0; j < crateDropTable.dropResult[i].amount; j++)
                {
                    Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(0, lootDropRange);
                    Vector3 position = transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
                    RaycastHit hit;
                    if (Physics.Raycast(position + Vector3.up * lootDropRange, Vector3.down, out hit, raycastDistance, groundMask)) // On projette le raycast et on cherche une collision entre celui ci et le terrain
                    {
                        position.y = hit.point.y;
                    }
                    GameObject lootObj = Instantiate(crateDropTable.dropResult[i].entry.itemRef.prefab, position, crateDropTable.dropResult[i].entry.itemRef.prefab.transform.rotation, lootParent);

                    // Décale l'objet pour qu'il soit posé sur le sol
                    lootObj.transform.position += Vector3.up;
                }
            }
        }
}
