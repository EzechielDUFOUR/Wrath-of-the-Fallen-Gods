using UnityEngine;

public class TombInteractable : MonoBehaviour, IInteractable, IInteractionPromptAnchor
{
    // Le spawner de crate devra instancier dynamiquement crateDropTable, groundMask, lootParent
    
    public MobTable minibossTable;
    private bool isOpen = false;
    private Animator _animator;
    private GameObject enemyPrefab;
    [SerializeField, FromContext] private Transform lootParent;
    [SerializeField, FromContext] private LayerMask groundMask;
    [SerializeField, FromContext] private EnemySpawner enemySpawner;
    [SerializeField] private float spawnRadius = 5f;
    void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    public void Interact()
    {
        if (CanInteract())
        {
            if (QuestManager.Instance != null) QuestManager.Instance.OnTombInteracted();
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
        _animator.SetBool("isOpen", true);
    }

    public Vector3 GetPromptWorldPosition(Transform viewerCamera)
    {
        return transform.position + new Vector3(0,2.5f,0);
    }

    public void OnTombAnimationEnd()
    {
        enemyPrefab = minibossTable.Roll();
        enemySpawner.SpawnEnemy(transform.position, spawnRadius, enemyPrefab, 8f);
    }
}
