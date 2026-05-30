// ClumpSystem.cs (remplacement complet)
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClumpSystem : MonoBehaviour
{
    [Header("Clump Settings")]
    [SerializeField] private float clumpRange = 3f;
    [SerializeField] private LayerMask xpOrbMask;
    [SerializeField] private int initialOverlapBufferSize = 128;
    [SerializeField] private int maxMergesPerCall = 12;

    private readonly List<GetXP> pendingOrbs = new List<GetXP>(256);
    private readonly HashSet<int> pendingIds = new HashSet<int>();
    private bool processScheduled;

    private Collider[] overlapBuffer;
    private readonly List<GetXP> candidates = new List<GetXP>(128);
    private readonly List<GetXP> bestGroup = new List<GetXP>(128);
    private readonly HashSet<int> idDedup = new HashSet<int>();
    private readonly HashSet<int> mergedThisCall = new HashSet<int>();

    private float clumpRangeSqr;
    private float candidateRange;

    private int scheduledFrame = -1;

    public static ClumpSystem Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        clumpRangeSqr = clumpRange * clumpRange;
        candidateRange = clumpRange * 2f;
        overlapBuffer = new Collider[Mathf.Max(32, initialOverlapBufferSize)];
    }

    public void ClumpFromSpawned(List<GetXP> spawnedOrbs)
    {
        if (spawnedOrbs == null || spawnedOrbs.Count == 0)
            return;

        mergedThisCall.Clear();
        int mergeCount = 0;

        for (int i = 0; i < spawnedOrbs.Count; i++)
        {
            GetXP seed = spawnedOrbs[i];
            if (seed == null)
                continue;

            int seedId = seed.GetInstanceID();
            if (mergedThisCall.Contains(seedId))
                continue;

            if (TryMergeBestClusterAround(seed, mergedThisCall))
            {
                mergeCount++;
                if (mergeCount >= maxMergesPerCall)
                    break;
            }
        }
    }

    public void EnqueueSpawned(List<GetXP> spawnedOrbs)
    {
        if (spawnedOrbs == null || spawnedOrbs.Count == 0)
            return;

        for (int i = 0; i < spawnedOrbs.Count; i++)
        {
            GetXP orb = spawnedOrbs[i];
            if (orb == null || orb.IsMergeLocked)
                continue;

            int id = orb.GetInstanceID();
            if (pendingIds.Add(id))
                pendingOrbs.Add(orb);
        }

        processScheduled = pendingOrbs.Count > 0;
        scheduledFrame = Time.frameCount;
    }

    private void LateUpdate()
    {
        if (!processScheduled)
            return;

        // Traite dans la meme frame (LateUpdate precede le rendu)
        if (scheduledFrame != Time.frameCount)
            return;

        processScheduled = false;

        if (pendingOrbs.Count > 0)
            ClumpFromSpawned(pendingOrbs);

        pendingOrbs.Clear();
        pendingIds.Clear();
    }


    private IEnumerator ProcessPendingEndOfFrame()
    {
        processScheduled = true;
        yield return new WaitForEndOfFrame();
        processScheduled = false;

        if (pendingOrbs.Count > 0)
            ClumpFromSpawned(pendingOrbs);

        pendingOrbs.Clear();
        pendingIds.Clear();
    }

    private void CollectCandidates(Vector3 center, float radius, HashSet<int> blockedIds, List<GetXP> outList)
    {
        outList.Clear();
        idDedup.Clear();

        int hitCount = OverlapWithAutoGrow(center, radius);

        for (int i = 0; i < hitCount; i++)
        {
            Collider col = overlapBuffer[i];
            if (col == null)
                continue;

            GetXP orb;
            if (!col.TryGetComponent<GetXP>(out orb) || orb == null || orb.IsMergeLocked)
                continue;

            int id = orb.GetInstanceID();
            if (blockedIds.Contains(id))
                continue;

            if (idDedup.Add(id))
                outList.Add(orb);
        }
    }

    private bool TryMergeBestClusterAround(GetXP seed, HashSet<int> blockedIds)
    {
        CollectCandidates(seed.transform.position, candidateRange, blockedIds, candidates);
        if (candidates.Count < 2)
            return false;

        // Trouve le centre potentiel qui couvre le plus d'orbes dans clumpRange
        GetXP bestCenter = null;
        int bestCount = 1;

        for (int i = 0; i < candidates.Count; i++)
        {
            GetXP center = candidates[i];
            Vector3 centerPos = center.transform.position;
            int count = 0;

            for (int j = 0; j < candidates.Count; j++)
            {
                Vector3 d = candidates[j].transform.position - centerPos;
                if (d.sqrMagnitude <= clumpRangeSqr)
                    count++;
            }

            if (count > bestCount)
            {
                bestCount = count;
                bestCenter = center;
            }
        }

        if (bestCenter == null || bestCount < 2)
            return false;

        bestGroup.Clear();
        Vector3 bestPos = bestCenter.transform.position;

        for (int i = 0; i < candidates.Count; i++)
        {
            GetXP orb = candidates[i];
            Vector3 d = orb.transform.position - bestPos;
            if (d.sqrMagnitude <= clumpRangeSqr)
                bestGroup.Add(orb);
        }

        if (bestGroup.Count < 2)
            return false;

        MergeKeepingOne(bestCenter, bestGroup, blockedIds);
        return true;
    }

    private int OverlapWithAutoGrow(Vector3 center, float radius)
    {
        while (true)
        {
            int hitCount = Physics.OverlapSphereNonAlloc(
                center,
                radius,
                overlapBuffer,
                xpOrbMask,
                QueryTriggerInteraction.Collide);

            if (hitCount < overlapBuffer.Length)
                return hitCount;

            overlapBuffer = new Collider[overlapBuffer.Length * 2];
        }
    }

    private void MergeKeepingOne(GetXP survivor, List<GetXP> group, HashSet<int> blockedIds)
    {
        int totalXP = 0;
        Vector3 weightedPos = Vector3.zero;

        for (int i = 0; i < group.Count; i++)
        {
            GetXP orb = group[i];
            int xp = orb.CurrentXP;
            totalXP += xp;
            weightedPos += orb.transform.position * xp;
        }

        Vector3 finalPos = weightedPos / Mathf.Max(1, totalXP);

        for (int i = 0; i < group.Count; i++)
        {
            GetXP orb = group[i];
            if (orb == null)
                continue;

            int id = orb.GetInstanceID();
            blockedIds.Add(id);

            if (orb == survivor)
                continue;

            orb.MarkMerged();
            Destroy(orb.gameObject);
        }

        survivor.SetXP(totalXP);
        survivor.transform.position = finalPos;
    }
}