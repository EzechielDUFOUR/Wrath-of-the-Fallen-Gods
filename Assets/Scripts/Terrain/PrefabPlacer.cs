using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

public class PrefabPlacer : MonoBehaviour
{
    public enum PlacementMode { Count, Percentage }

    [System.Serializable]
    public class PrefabEntry
    {
        public string label = "Object";
        public List<GameObject> Prefabs;
        public PlacementMode mode = PlacementMode.Count;
        public int countMin = 10, countMax = 10;
        [Range(0f, 100f)] public float percentage = 10f;

        public bool isPriority = false;
        public bool isStatue = false;

        [Header("Distances")]
        public float minDistIntra = 10f; // Distance entre deux groupes ou objets isolés
        public float minDistInter = 2f;  // Distance par rapport aux autres types d'objets

        [Header("Border Avoidance")]
        public float minDistanceFromBorder = 5f;

        [Header("Clustering (Grouping)")]
        public bool useClustering = false;
        public int minPack = 3;
        public int maxPack = 8;
        public float clusterRadius = 4f;

        [Header("Random transforms")]
        public Vector3 minScale = Vector3.one;
        public Vector3 maxScale = Vector3.one;
        public bool alignToNormal = false;
        public float yOffset = 0f;

        [Header("Minimap")]
        public Sprite minimapIcon;
        public Color iconColor = Color.white;
        public float iconScale = 5f;
        public float iconScaleMultiplier = 1f;

        [Header("Hierarchy")]
        public Transform parent;

        [HideInInspector] public List<Vector3> internalPlacedPositions = new List<Vector3>();
    }

    [SerializeField] private TerrainGeneration terrainGenerator;
    public LayerMask groundMask;
    public List<GameObject> StatuePrefabs;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform indicatorParent, projectilesParent;
    [SerializeField] private List<PrefabEntry> prefabEntries = new List<PrefabEntry>();
    public Action OnPlayerSpawned;

    // --- OPTIMISATION : Remplacement de la liste lourde par un dictionnaire de coordonnées de grille ---
    private Dictionary<Vector2Int, Vector3> gridOccupiedPositions = new Dictionary<Vector2Int, Vector3>();
    private float gridCellSize = 3f; 

    void OnEnable() { if (terrainGenerator != null) terrainGenerator.OnIslandGenerated += OnIslandReady; }
    void OnDisable() { if (terrainGenerator != null) terrainGenerator.OnIslandGenerated -= OnIslandReady; }
    void Awake() { GameEvents.Instance.ChangeState(GameEvents.GameState.Gameplay); }
    void OnIslandReady() { StartCoroutine(PlacementRoutine()); }

    IEnumerator PlacementRoutine()
    {
        // On attend un tout petit peu pour s'assurer que la géométrie du terrain est physiquement présente pour les Raycasts
        yield return new WaitForSeconds(0.1f);

        // Nettoyage
        gridOccupiedPositions.Clear();
        foreach (var e in prefabEntries) e.internalPlacedPositions.Clear();
        foreach (Transform child in transform) Destroy(child.gameObject);

        // --- PHASE 1 : PRIORITAIRES ---
        foreach (var entry in prefabEntries)
        {
            if (entry.Prefabs.Count == 0 && !entry.isStatue) continue;
            if (!entry.isPriority) continue;

            if (entry.isStatue)
            {
                List<GameObject> validStatues = new List<GameObject>();
                var mainDivName = DivinityManager.Instance.mainDivinity.divinityName;

                foreach (GameObject sPrefab in StatuePrefabs)
                {
                    if (sPrefab.GetComponent<Statue>().divinity != mainDivName)
                    {
                        validStatues.Add(sPrefab);
                    }
                }

                Shuffle(validStatues);

                int statuesToPlace = Mathf.Min(3, validStatues.Count);
                for (int i = 0; i < statuesToPlace; i++)
                {
                    entry.Prefabs = new List<GameObject> { validStatues[i] };
                    entry.countMin = 2;
                    entry.countMax = 2;
                    
                    PlaceEntry(entry);
                }
            }
            else
            {
                PlaceEntry(entry);
            }
        }

        // --- PHASE 2 : VRAC MÉLANGÉ ---
        List<CandidatePoint> mixedPool = new List<CandidatePoint>();
        foreach (var entry in prefabEntries)
        {
            if (entry.Prefabs.Count == 0 || entry.isPriority) continue;

            List<Vector2> points = GeneratePoissonPoints(terrainGenerator.XSize, terrainGenerator.ZSize, entry.minDistIntra);
            
            int desiredTotal = entry.mode == PlacementMode.Count 
                ? UnityEngine.Random.Range(entry.countMin, entry.countMax + 1) 
                : Mathf.RoundToInt(points.Count * (entry.percentage / 100f));

            int pointsToTake;
            if (entry.useClustering)
            {
                float avgPack = (entry.minPack + entry.maxPack) / 2f;
                pointsToTake = Mathf.CeilToInt(desiredTotal / avgPack);
            }
            else
            {
                pointsToTake = desiredTotal;
            }

            pointsToTake = Mathf.Min(pointsToTake, points.Count);
            Shuffle(points);

            for (int i = 0; i < pointsToTake; i++)
                mixedPool.Add(new CandidatePoint { pos = points[i], config = entry });
            
            // Pour éviter de bloquer le jeu si tu as énormément d'entrées différentes
            yield return null;
        }

        Shuffle(mixedPool);

        // Pour éviter un énorme pic de lag sur les gros nombres (comme 3000 cailloux)
        // On traite par paquets et on coupe avec un yield si ça prend trop de temps
        int counter = 0;
        foreach (var candidate in mixedPool)
        {
            TryPlaceObject(candidate.config, candidate.pos);
            
            counter++;
            if (counter % 500 == 0) // Toutes les 500 tentatives, on laisse Unity respirer une image
                yield return null;
        }

        SpawnPlayerFromPoisson();
        yield return null;
    }

    void SpawnPlayerFromPoisson()
    {
        if (playerPrefab == null || terrainGenerator == null) return;

        List<Vector2> points = GeneratePoissonPoints(terrainGenerator.XSize, terrainGenerator.ZSize, 10f);
        Shuffle(points);

        foreach (var p in points)
        {
            if (terrainGenerator.GetIslandMaskPublic(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y)) < 0.05f)
                continue;

            Vector3 origin = terrainGenerator.transform.position + new Vector3(p.x, 500f, p.y);
            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 1000f, groundMask))
                continue;

            GameObject playerGO = Instantiate(playerPrefab, hit.point, Quaternion.identity);
            playerGO.name = "Player";
            Debug.Log("Player spawned");
            OnPlayerSpawned?.Invoke();
            var ph = playerGO.GetComponent<PlayerHealth>();
            if (ph != null) ph.indicatorParent = indicatorParent;
            playerGO.GetComponentInChildren<WeaponPoser>().projectileParent = projectilesParent;

            break;
        }
    }

    void PlaceEntry(PrefabEntry entry)
    {
        List<Vector2> points = GeneratePoissonPoints(terrainGenerator.XSize, terrainGenerator.ZSize, entry.minDistIntra);
        Shuffle(points);

        int desiredTotal = UnityEngine.Random.Range(entry.countMin, entry.countMax + 1);
        int placedCount = 0;

        for (int i = 0; i < points.Count && placedCount < desiredTotal; i++)
        {
            if (TryPlaceObject(entry, points[i]))
            {
                placedCount += entry.useClustering ? UnityEngine.Random.Range(entry.minPack, entry.maxPack + 1) : 1;
            }
        }
    }

    struct CandidatePoint { public Vector2 pos; public PrefabEntry config; }

    bool TryPlaceObject(PrefabEntry entry, Vector2 basePt)
    {
        int spawnCount = entry.useClustering ? UnityEngine.Random.Range(entry.minPack, entry.maxPack + 1) : 1;
        bool atLeastOnePlaced = false;

        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 finalPt = basePt;
            if (i > 0 && entry.useClustering)
            {
                float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float dist = UnityEngine.Random.Range(0.5f, entry.clusterRadius);
                finalPt += new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * dist;
            }

            if (terrainGenerator.GetIslandMaskPublic(Mathf.RoundToInt(finalPt.x), Mathf.RoundToInt(finalPt.y)) < 0.05f) continue;
            if (IsTooCloseToBorder(finalPt, entry.minDistanceFromBorder)) continue;

            Vector3 tPos = terrainGenerator.transform.position;
            Vector3 rayOrigin = new Vector3(tPos.x + finalPt.x, tPos.y + 500f, tPos.z + finalPt.y);

            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 1000f, groundMask))
            {
                float currentIntra = i > 0 ? 0.3f : entry.minDistIntra;

                if (IsPositionInvalid(hit.point, entry, currentIntra)) continue;

                SpawnPrefab(entry, hit);
                atLeastOnePlaced = true;
                
                entry.internalPlacedPositions.Add(hit.point);
                
                // --- OPTIMISATION : On enregistre dans notre dictionnaire de grille ---
                Vector2Int gridPos = new Vector2Int(Mathf.FloorToInt(hit.point.x / gridCellSize), Mathf.FloorToInt(hit.point.z / gridCellSize));
                gridOccupiedPositions[gridPos] = hit.point;
            }
        }
        return atLeastOnePlaced;
    }

    bool IsPositionInvalid(Vector3 targetPos, PrefabEntry entry, float intraDist)
    {
        // On garde ton check intra-groupe d'origine qui est rapide
        foreach (Vector3 pos in entry.internalPlacedPositions)
            if (Vector3.Distance(targetPos, pos) < intraDist) return true;

        // --- OPTIMISATION CHIRURGICALE ---
        // Au lieu de boucler sur TOUS les objets du jeu, on regarde juste la cellule courante de la grille et ses voisines.
        int centerCellX = Mathf.FloorToInt(targetPos.x / gridCellSize);
        int centerCellY = Mathf.FloorToInt(targetPos.z / gridCellSize);

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector2Int neighborCell = new Vector2Int(centerCellX + x, centerCellY + y);
                if (gridOccupiedPositions.TryGetValue(neighborCell, out Vector3 otherPos))
                {
                    // Si on teste un objet du même type qui est géré par l'intraDist au-dessus, on ignore
                    if (entry.internalPlacedPositions.Contains(otherPos)) continue;

                    if (Vector3.Distance(targetPos, otherPos) < entry.minDistInter) 
                        return true;
                }
            }
        }
        return false;
    }

    bool IsTooCloseToBorder(Vector2 point, float borderDistance)
    {
        int checks = 16;
        for (int i = 0; i < checks; i++)
        {
            float angle = (Mathf.PI * 2f / checks) * i;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 checkPoint = point + dir * borderDistance;

            if (checkPoint.x < 0 || checkPoint.x >= terrainGenerator.XSize || checkPoint.y < 0 || checkPoint.y >= terrainGenerator.ZSize)
                return true;

            if (terrainGenerator.GetIslandMaskPublic(Mathf.RoundToInt(checkPoint.x), Mathf.RoundToInt(checkPoint.y)) < 0.05f)
                return true;
        }
        return false;
    }

    void SpawnPrefab(PrefabEntry entry, RaycastHit hit)
    {
        GameObject prefab = GetRandomValidPrefab(entry);
        if (prefab == null) return;
        
        Vector3 spawnPos = hit.point + Vector3.up * entry.yOffset;
        
        Quaternion spawnRot = entry.alignToNormal
            ? Quaternion.FromToRotation(Vector3.up, hit.normal) * prefab.transform.rotation
            : prefab.transform.rotation;
        spawnRot *= Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);

        GameObject go = Instantiate(prefab, spawnPos, spawnRot, entry.parent != null ? entry.parent : transform);

        Sprite iconToUse = entry.minimapIcon; 

        Statue statueComponent = go.GetComponent<Statue>();
        if (statueComponent != null)
        {
            var data = DivinityManager.Instance.GetDivinityData(statueComponent.divinity);
            if (data != null && data.divinityLogo != null)
            {
                iconToUse = data.divinityLogo;
            }
        }
        if (iconToUse != null)
        {
            GameObject iconObj = new GameObject("MinimapIcon");
            iconObj.transform.SetParent(go.transform);
            iconObj.transform.localPosition = new Vector3(0, 20, 0); 
            iconObj.transform.rotation = Quaternion.Euler(90, 0, 0); 
            float finalSpawnScale = entry.iconScale * entry.iconScaleMultiplier;

            iconObj.transform.localScale = Vector3.one * finalSpawnScale;

            SpriteRenderer sr = iconObj.AddComponent<SpriteRenderer>();
            sr.sprite = iconToUse;
            sr.color = entry.iconColor;

            iconObj.layer = LayerMask.NameToLayer("MiniMapONLY");
        }

        go.transform.localScale = new Vector3(
            UnityEngine.Random.Range(entry.minScale.x, entry.maxScale.x),
            UnityEngine.Random.Range(entry.minScale.y, entry.maxScale.y),
            UnityEngine.Random.Range(entry.minScale.z, entry.maxScale.z)
        );

        SpawnContext context = (entry.parent != null) 
            ? entry.parent.GetComponentInParent<SpawnContext>() 
            : GetComponentInParent<SpawnContext>();
        
        if (context != null) SpawnContextInjector.Inject(go, context);
    }

    GameObject GetRandomValidPrefab(PrefabEntry entry)
    {
        if (entry.Prefabs == null || entry.Prefabs.Count == 0) return null;

        for (int i = entry.Prefabs.Count - 1; i >= 0; i--)
        {
            if (entry.Prefabs[i] == null) entry.Prefabs.RemoveAt(i);
        }

        if (entry.Prefabs.Count == 0) return null;
        return entry.Prefabs[UnityEngine.Random.Range(0, entry.Prefabs.Count)];
    }

    List<Vector2> GeneratePoissonPoints(int width, int height, float minDist)
    {
        float cellSize = minDist / Mathf.Sqrt(2f);
        int gridW = Mathf.Max(1, Mathf.CeilToInt(width / cellSize));
        int gridH = Mathf.Max(1, Mathf.CeilToInt(height / cellSize));
        int[,] grid = new int[gridW, gridH];
        for (int x = 0; x < gridW; x++) for (int y = 0; y < gridH; y++) grid[x, y] = -1;

        List<Vector2> points = new List<Vector2>();
        List<Vector2> active = new List<Vector2>();

        for (int i = 0; i < 100; i++)
        {
            Vector2 p = new Vector2(UnityEngine.Random.Range(0f, width), UnityEngine.Random.Range(0f, height));
            if (terrainGenerator.GetIslandMaskPublic(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y)) >= 0.05f)
            {
                active.Add(p);
                points.Add(p);
                grid[(int)(p.x / cellSize), (int)(p.y / cellSize)] = points.Count - 1;
            }
        }

        int globalSafety = 0;
        while (active.Count > 0 && globalSafety < 50000)
        {
            globalSafety++;
            int idx = UnityEngine.Random.Range(0, active.Count);
            Vector2 center = active[idx];
            bool found = false;

            for (int i = 0; i < 10; i++)
            {
                float angle = UnityEngine.Random.value * Mathf.PI * 2f;
                float dist = UnityEngine.Random.Range(minDist, minDist * 2f);
                Vector2 candidate = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * dist;

                if (candidate.x >= 0 && candidate.x < width && candidate.y >= 0 && candidate.y < height)
                {
                    if (terrainGenerator.GetIslandMaskPublic(Mathf.RoundToInt(candidate.x), Mathf.RoundToInt(candidate.y)) < 0.05f) continue;

                    int gx = (int)(candidate.x / cellSize);
                    int gy = (int)(candidate.y / cellSize);
                    
                    if (IsFarEnough(candidate, grid, points, cellSize, minDist, gridW, gridH))
                    {
                        grid[gx, gy] = points.Count;
                        points.Add(candidate);
                        active.Add(candidate);
                        found = true;
                        break;
                    }
                }
            }
            if (!found) active.RemoveAt(idx);
        }
        return points;
    }

    bool IsFarEnough(Vector2 candidate, int[,] grid, List<Vector2> points, float cellSize, float minDist, int gridW, int gridH)
    {
        int gx = (int)(candidate.x / cellSize);
        int gy = (int)(candidate.y / cellSize);
        for (int x = Mathf.Max(0, gx - 2); x <= Mathf.Min(gx + 2, gridW - 1); x++)
            for (int y = Mathf.Max(0, gy - 2); y <= Mathf.Min(gridH - 1, gy + 2); y++)
                if (grid[x, y] != -1 && Vector2.Distance(candidate, points[grid[x, y]]) < minDist) return false;
        return true;
    }

    void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            T temp = list[i]; list[i] = list[j]; list[j] = temp;
        }
    }
}