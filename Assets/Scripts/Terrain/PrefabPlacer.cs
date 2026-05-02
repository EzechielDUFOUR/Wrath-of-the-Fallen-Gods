using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PrefabPlacer : MonoBehaviour
{
    public enum PlacementMode { Count, Percentage }

    [System.Serializable]
    public class PrefabEntry
    {
        public string label = "Object";
        public GameObject prefab;
        public PlacementMode mode = PlacementMode.Count;
        public int countMin = 10, countMax = 10;
        [Range(0f, 100f)] public float percentage = 10f;

        public bool isPriority = false;

        [Header("Distances")]
        public float minDistIntra = 10f; // Distance entre deux objets de ce type (ex: Arbre/Arbre)
        public float minDistInter = 2f;  // Distance minimum par rapport aux autres types (ex: Arbre/Caillou)

        [Header("Random transforms")]
        public Vector3 minScale = Vector3.one;
        public Vector3 maxScale = Vector3.one;
        public bool alignToNormal = false;
        public float yOffset = 0f;

        [Header("Hierarchy")]
        public Transform parent;

        // Liste interne pour cet objet précis
        [HideInInspector] public List<Vector3> internalPlacedPositions = new List<Vector3>();

    }

    [SerializeField] private TerrainGeneration terrainGenerator;
    [SerializeField] private List<PrefabEntry> prefabEntries = new List<PrefabEntry>();

    // Liste globale pour tous les objets de la scène
    private List<Vector3> allPlacedPositions = new List<Vector3>();

    void OnEnable() { if (terrainGenerator != null) terrainGenerator.OnIslandGenerated += OnIslandReady; }
    void OnDisable() { if (terrainGenerator != null) terrainGenerator.OnIslandGenerated -= OnIslandReady; }

    void OnIslandReady() { StartCoroutine(PlacementRoutine()); }

    IEnumerator PlacementRoutine()
    {
        yield return new WaitForEndOfFrame();

        allPlacedPositions.Clear();
        foreach (var e in prefabEntries) e.internalPlacedPositions.Clear();
        foreach (Transform child in transform) Destroy(child.gameObject);

        // --- PHASE 1 : PRIORITAIRES ---
        foreach (var entry in prefabEntries)
        {
            if (entry.prefab == null || !entry.isPriority) continue;

            int count = Random.Range(entry.countMin, entry.countMax + 1);
            // On génère avec la distance Intra (la plus grande généralement)
            List<Vector2> points = GeneratePoissonPoints(terrainGenerator.XSize, terrainGenerator.ZSize, entry.minDistIntra);
            points = FilterLandPoints(points);
            Shuffle(points);

            int placed = 0;
            for (int i = 0; i < points.Count && placed < count; i++)
            {
                if (TryPlaceObject(entry, points[i])) placed++;
            }
        }

        // --- PHASE 2 : VRAC MÉLANGÉ ---
        List<CandidatePoint> mixedPool = new List<CandidatePoint>();
        foreach (var entry in prefabEntries)
        {
            if (entry.prefab == null || entry.isPriority) continue;

            List<Vector2> points = GeneratePoissonPoints(terrainGenerator.XSize, terrainGenerator.ZSize, entry.minDistIntra);
            points = FilterLandPoints(points);

            int targetCount = entry.mode == PlacementMode.Count
                ? Random.Range(entry.countMin, entry.countMax + 1)
                : Mathf.RoundToInt(points.Count * (entry.percentage / 100f));

            for (int i = 0; i < Mathf.Min(targetCount, points.Count); i++)
                mixedPool.Add(new CandidatePoint { pos = points[i], config = entry });
        }

        Shuffle(mixedPool);

        foreach (var candidate in mixedPool)
        {
            TryPlaceObject(candidate.config, candidate.pos);
        }
        yield return null;
    }

    struct CandidatePoint { public Vector2 pos; public PrefabEntry config; }

    bool TryPlaceObject(PrefabEntry entry, Vector2 pt)
    {
        Vector3 tPos = terrainGenerator.transform.position;
        Vector3 rayOrigin = new Vector3(tPos.x + pt.x, tPos.y + 500f, tPos.z + pt.y);

        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 1000f))
        {
            // 1. VERIFICATION INTRA-OBJET (Est-ce que je suis trop proche d'un frère ?)
            foreach (Vector3 pos in entry.internalPlacedPositions)
            {
                if (Vector3.Distance(hit.point, pos) < entry.minDistIntra) return false;
            }

            // 2. VERIFICATION INTER-OBJET (Est-ce que je suis trop proche d'un étranger ?)
            foreach (Vector3 pos in allPlacedPositions)
            {
                // On vérifie si ce point est dans la liste globale 
                // MAIS on ignore les points qui sont dans notre propre liste interne (déjà testé au dessus)
                if (entry.internalPlacedPositions.Contains(pos)) continue;

                if (Vector3.Distance(hit.point, pos) < entry.minDistInter) return false;
            }

            // --- SPAWN ---
            Vector3 spawnPos = hit.point + Vector3.up * entry.yOffset;
            Quaternion baseRot = entry.prefab.transform.rotation;
            Quaternion spawnRot = entry.alignToNormal
                ? Quaternion.FromToRotation(Vector3.up, hit.normal) * baseRot
                : baseRot;

            spawnRot *= Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            GameObject go = Instantiate(entry.prefab, spawnPos, spawnRot, entry.parent);

            // Inject from context on the parent (or fallback to placer)
            SpawnContext context = null;
            if (entry.parent != null) context = entry.parent.GetComponentInParent<SpawnContext>();
            if (context == null) context = GetComponentInParent<SpawnContext>();

            SpawnContextInjector.Inject(go, context);
            
            go.transform.localScale = new Vector3(
                Random.Range(entry.minScale.x, entry.maxScale.x),
                Random.Range(entry.minScale.y, entry.maxScale.y),
                Random.Range(entry.minScale.z, entry.maxScale.z)
            );

            // Enregistrement
            entry.internalPlacedPositions.Add(hit.point);
            allPlacedPositions.Add(hit.point);
            return true;
        }
        return false;
    }

    // Algorithme Poisson 
    List<Vector2> GeneratePoissonPoints(int width, int height, float minDist)
    {
        float cellSize = minDist / Mathf.Sqrt(2f);
        int gridW = Mathf.CeilToInt(width / cellSize) + 1;
        int gridH = Mathf.CeilToInt(height / cellSize) + 1;
        int[,] grid = new int[gridW, gridH];
        for (int x = 0; x < gridW; x++) for (int y = 0; y < gridH; y++) grid[x, y] = -1;

        List<Vector2> points = new List<Vector2>();
        List<Vector2> active = new List<Vector2>();
        active.Add(new Vector2(width / 2f, height / 2f));

        int safety = 0;
        while (active.Count > 0 && safety < 2000)
        {
            safety++;
            int idx = Random.Range(0, active.Count);
            Vector2 center = active[idx];
            bool found = false;
            for (int i = 0; i < 20; i++)
            {
                float angle = Random.value * Mathf.PI * 2f;
                Vector2 candidate = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(minDist, minDist * 2f);
                if (candidate.x >= 0 && candidate.x < width && candidate.y >= 0 && candidate.y < height)
                {
                    int gx = (int)(candidate.x / cellSize); int gy = (int)(candidate.y / cellSize);
                    bool ok = true;
                    for (int x = Mathf.Max(0, gx - 2); x <= Mathf.Min(gx + 2, gridW - 1); x++)
                        for (int y = Mathf.Max(0, gy - 2); y <= Mathf.Min(gy + 2, gridH - 1); y++)
                            if (grid[x, y] != -1 && Vector2.Distance(candidate, points[grid[x, y]]) < minDist) ok = false;
                    if (ok) { grid[gx, gy] = points.Count; points.Add(candidate); active.Add(candidate); found = true; break; }
                }
            }
            if (!found) active.RemoveAt(idx);
        }
        return points;
    }

    List<Vector2> FilterLandPoints(List<Vector2> points)
    {
        List<Vector2> result = new List<Vector2>();
        foreach (var p in points)
        {
            if (terrainGenerator.GetIslandMaskPublic(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y)) >= 0.05f)
                result.Add(p);
        }
        return result;
    }

    void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T temp = list[i]; list[i] = list[j]; list[j] = temp;
        }
    }
}