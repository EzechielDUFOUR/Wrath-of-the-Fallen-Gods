using UnityEngine;
using System.Collections.Generic;

public class LootManager : MonoBehaviour
{
    [SerializeField] private float lootDropRange = 1.5f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float itemHeight = 1.5f;

    private readonly List<GetXP> spawnedXpBuffer = new List<GetXP>(32);

    public static LootManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void InstantiateLoot(DropTable dropTable, Transform lootParent, Transform spawn, float coef = 1f)
    {
        float raycastDistance = 30f;
        spawnedXpBuffer.Clear();

        for (int i = 0; i < dropTable.dropResult.Count; i++)
        {
            for (int j = 0; j < dropTable.dropResult[i].amount; j++)
            {
                Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(0, lootDropRange);
                Vector3 position = spawn.position + new Vector3(randomCircle.x, 0f, randomCircle.y);

                RaycastHit hit;
                if (Physics.Raycast(position + Vector3.up * lootDropRange, Vector3.down, out hit, raycastDistance, groundMask))
                {
                    position.y = hit.point.y;
                }

                GameObject lootObj = Instantiate(
                    dropTable.dropResult[i].entry.itemRef.prefab,
                    position,
                    dropTable.dropResult[i].entry.itemRef.prefab.transform.rotation,
                    lootParent);

                lootObj.transform.position += Vector3.up * itemHeight;

                if (dropTable.dropResult[i].entry.type == DropType.XP)
                {
                    GetXP xpOrb;
                    if (lootObj.TryGetComponent<GetXP>(out xpOrb))
                    {
                        int baseXp = xpOrb.CurrentXP;
                        int scaledXp = Mathf.Max(1, Mathf.RoundToInt(baseXp * coef));
                        xpOrb.SetXP(scaledXp);
                        spawnedXpBuffer.Add(xpOrb);
                    }
                }
            }
        }

        if (spawnedXpBuffer.Count > 0 && ClumpSystem.Instance != null)
        {
            ClumpSystem.Instance.ClumpFromSpawned(spawnedXpBuffer);
        }
    }
}