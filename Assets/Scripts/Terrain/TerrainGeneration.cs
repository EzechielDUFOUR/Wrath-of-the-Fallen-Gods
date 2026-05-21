using UnityEngine;
using System;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class TerrainGeneration : MonoBehaviour
{
    [Header("Size")]
    [SerializeField] int xSize = 400;
    [SerializeField] int zSize = 400;
    [SerializeField] float edgeMargin = 30f;

    [Header("Noise")]
    [SerializeField] float noiseScale = 0.03f;
    [SerializeField] float heightMultiplier = 150f;

    [Header("Island Shape")]
    [SerializeField] float islandThreshold = 0.05f;

    [Header("Islands")]
    [SerializeField] int islandCount = 5;
    [SerializeField] float islandRadius = 50f;

    [Header("Shore Smoothing")]
    [SerializeField] float shoreFade = 0.03f; // largeur de transition (utilisé pour atténuer le bottom)

    [Header("Normal Smoothing")]
    [SerializeField] float normalStrength = 2f; // Conservé mais non utilisé directement ici

    private Vector2[] islandCenters;

    [Header("Connections and distances")]
    [SerializeField] float minDistanceBetweenIslands = 60f;

    [Header("Pruning")]
    [SerializeField] int minIslandCellSize = 60; // non utilisé ici (optionnel pour post-traitement)

    public Action OnIslandGenerated;
    public int XSize => xSize;
    public int ZSize => zSize;

    public float GetIslandMaskPublic(int x, int z) => GetIslandMask(x, z);

    private Mesh mesh;
    private int vertCount;

    void Start()
    {
        mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        GetComponent<MeshFilter>().mesh = mesh;

        islandCenters = new Vector2[islandCount];

        for (int i = 0; i < islandCount; i++)
        {
            Vector2 pos;
            bool valid;

            do
            {
                valid = true;

                pos = new Vector2(
                    UnityEngine.Random.Range(edgeMargin, xSize - edgeMargin),
                    UnityEngine.Random.Range(edgeMargin, zSize - edgeMargin)
                );

                for (int j = 0; j < i; j++)
                {
                    if (Vector2.Distance(pos, islandCenters[j]) < minDistanceBetweenIslands)
                    {
                        valid = false;
                        break;
                    }
                }
            }
            while (!valid);

            islandCenters[i] = pos;
        }

        GenerateIsland();
    }

    float FractalNoise(float x, float z)
    {
        float total = 0;
        float frequency = 1;
        float amplitude = 1;

        for (int i = 0; i < 4; i++)
        {
            total += Mathf.PerlinNoise(x * noiseScale * frequency, z * noiseScale * frequency) * amplitude;
            frequency *= 2f;
            amplitude *= 0.5f;
        }

        return total;
    }

    void GenerateIsland()
    {
        // basic sizes
        vertCount = (xSize + 1) * (zSize + 1);

        // 1) pré-calcul du mask par sommet
        float[,] vertexMask = new float[xSize + 1, zSize + 1];
        for (int zz = 0; zz <= zSize; zz++)
            for (int xx = 0; xx <= xSize; xx++)
                vertexMask[xx, zz] = GetIslandMask(xx, zz);

        // Optionnel : léger blur pour enlever le "bruit" du mask (décommente si besoin)
        // vertexMask = SmoothMask(vertexMask, xSize + 1, zSize + 1, 1);

            {
        // 1) cell occupancy (moyenne des 4 sommets)
        bool[,] cellLand = new bool[xSize, zSize];
        for (int cz = 0; cz < zSize; cz++)
        {
            for (int cx = 0; cx < xSize; cx++)
            {
                float m00 = vertexMask[cx, cz];
                float m10 = vertexMask[cx + 1, cz];
                float m01 = vertexMask[cx, cz + 1];
                float m11 = vertexMask[cx + 1, cz + 1];
                float avg = (m00 + m10 + m01 + m11) * 0.25f;
                cellLand[cx, cz] = avg >= islandThreshold;
            }
        }

        // 2) flood-fill pour trouver les composantes connectées
        int[,] compIndex = new int[xSize, zSize];
        for (int cx = 0; cx < xSize; cx++)
            for (int cz = 0; cz < zSize; cz++)
                compIndex[cx, cz] = -1;

        List<int> compSizes = new List<int>();
        Vector2Int[] dirs = new Vector2Int[] {
            new Vector2Int(1,0), new Vector2Int(-1,0), new Vector2Int(0,1), new Vector2Int(0,-1)
        };

        int compId = 0;
        for (int cz = 0; cz < zSize; cz++)
        {
            for (int cx = 0; cx < xSize; cx++)
            {
                if (!cellLand[cx, cz] || compIndex[cx, cz] != -1) continue;
                int size = 0;
                Queue<Vector2Int> q = new Queue<Vector2Int>();
                q.Enqueue(new Vector2Int(cx, cz));
                compIndex[cx, cz] = compId;
                while (q.Count > 0)
                {
                    var p = q.Dequeue();
                    size++;
                    foreach (var d in dirs)
                    {
                        int nx = p.x + d.x;
                        int nz = p.y + d.y;
                        if (nx >= 0 && nx < xSize && nz >= 0 && nz < zSize && cellLand[nx, nz] && compIndex[nx, nz] == -1)
                        {
                            compIndex[nx, nz] = compId;
                            q.Enqueue(new Vector2Int(nx, nz));
                        }
                    }
                }
                compSizes.Add(size);
                compId++;
            }
        }

        // 3) décider quelles composantes garder
        if (compId > 0)
        {
            List<int> order = new List<int>(compId);
            for (int i = 0; i < compId; i++) order.Add(i);
            order.Sort((a, b) => compSizes[b].CompareTo(compSizes[a])); // décroissant

            bool[] keepComp = new bool[compId];
            for (int i = 0; i < order.Count; i++)
                keepComp[order[i]] = (i < islandCount); // garder au plus islandCount plus grandes

            // s'assurer de garder au moins la plus grande
            keepComp[order[0]] = true;

            // enlever les composantes trop petites (sauf la plus grande)
            for (int i = 0; i < compId; i++)
            {
                if (!keepComp[i]) continue;
                if (i == order[0]) continue;
                if (compSizes[i] < minIslandCellSize) keepComp[i] = false;
            }

            // 4) appliquer au vertexMask : si un sommet n'appartient à aucune cellule gardée, on le met à 0
            for (int vz = 0; vz <= zSize; vz++)
            {
                for (int vx = 0; vx <= xSize; vx++)
                {
                    bool keepVertex = false;
                    for (int ox = -1; ox <= 0 && !keepVertex; ox++)
                    {
                        for (int oz = -1; oz <= 0 && !keepVertex; oz++)
                        {
                            int cx = vx + ox;
                            int cz = vz + oz;
                            if (cx >= 0 && cx < xSize && cz >= 0 && cz < zSize)
                            {
                                int cid = compIndex[cx, cz];
                                if (cid >= 0 && keepComp[cid]) keepVertex = true;
                            }
                        }
                    }
                    if (!keepVertex) vertexMask[vx, vz] = 0f;
                }
            }
        }
    }

        // 2) structures de cache pour récupérer/partager les vertices d'arêtes et de coins
        int[,] horizEdgeIdx = new int[xSize, zSize + 1]; // edge entre (x,z) et (x+1,z)
        int[,] vertEdgeIdx = new int[xSize + 1, zSize];  // edge entre (x,z) et (x,z+1)
        int[,] cornerIdx = new int[xSize + 1, zSize + 1];

        for (int a = 0; a < xSize; a++)
            for (int b = 0; b < zSize + 1; b++)
                horizEdgeIdx[a, b] = -1;
        for (int a = 0; a < xSize + 1; a++)
            for (int b = 0; b < zSize; b++)
                vertEdgeIdx[a, b] = -1;
        for (int a = 0; a <= xSize; a++)
            for (int b = 0; b <= zSize; b++)
                cornerIdx[a, b] = -1;

        List<Vector3> topVerts = new List<Vector3>();
        List<int> topTris = new List<int>();

        // helpers locaux
        int GetCornerIdx(int cx, int cz)
        {
            int id = cornerIdx[cx, cz];
            if (id != -1) return id;
            id = topVerts.Count;
            topVerts.Add(new Vector3(cx, 0f, cz));
            cornerIdx[cx, cz] = id;
            return id;
        }

        int GetHorizEdgeIdx(int ex, int ez)
        {
            // edge between (ex,ez) and (ex+1, ez)
            int id = horizEdgeIdx[ex, ez];
            if (id != -1) return id;
            float mA = vertexMask[ex, ez];
            float mB = vertexMask[ex + 1, ez];
            float denom = mB - mA;
            float t = Mathf.Approximately(denom, 0f) ? 0.5f : Mathf.Clamp01((islandThreshold - mA) / denom);
            Vector3 p = new Vector3(ex + t, 0f, ez);
            id = topVerts.Count;
            topVerts.Add(p);
            horizEdgeIdx[ex, ez] = id;
            return id;
        }

        int GetVertEdgeIdx(int ex, int ez)
        {
            // edge between (ex,ez) and (ex,ez+1)
            int id = vertEdgeIdx[ex, ez];
            if (id != -1) return id;
            float mA = vertexMask[ex, ez];
            float mB = vertexMask[ex, ez + 1];
            float denom = mB - mA;
            float t = Mathf.Approximately(denom, 0f) ? 0.5f : Mathf.Clamp01((islandThreshold - mA) / denom);
            Vector3 p = new Vector3(ex, 0f, ez + t);
            id = topVerts.Count;
            topVerts.Add(p);
            vertEdgeIdx[ex, ez] = id;
            return id;
        }

        void AddTopTriangle(List<int> tris, List<Vector3> verts, int a, int b, int c)
        {
            // assure orientation ascendante en Y (CCW vu de dessus)
            Vector3 va = verts[a], vb = verts[b], vc = verts[c];
            Vector3 cross = Vector3.Cross(vb - va, vc - va);
            if (cross.y < 0f)
            {
                tris.Add(a); tris.Add(c); tris.Add(b);
            }
            else
            {
                tris.Add(a); tris.Add(b); tris.Add(c);
            }
        }

        // PRE-CREATION FORCÉE : créer tous les coins et intersections pour garantir indices partagés
        for (int zz = 0; zz <= zSize; zz++)
        {
            for (int xx = 0; xx <= xSize; xx++)
                GetCornerIdx(xx, zz);
        }

        for (int zz = 0; zz <= zSize; zz++)
        {
            for (int xx = 0; xx < xSize; xx++)
                GetHorizEdgeIdx(xx, zz);
        }

        for (int zz = 0; zz < zSize; zz++)
        {
            for (int xx = 0; xx <= xSize; xx++)
                GetVertEdgeIdx(xx, zz);
        }

        // 3) pour chaque cellule, extraire le polygone intérieur (marching squares)
        for (int z = 0; z < zSize; z++)
        {
            for (int x = 0; x < xSize; x++)
            {
                float m0 = vertexMask[x, z];
                float m1 = vertexMask[x + 1, z];
                float m2 = vertexMask[x + 1, z + 1];
                float m3 = vertexMask[x, z + 1];

                bool i0 = m0 >= islandThreshold;
                bool i1 = m1 >= islandThreshold;
                bool i2 = m2 >= islandThreshold;
                bool i3 = m3 >= islandThreshold;

                int caseIndex = (i0 ? 1 : 0) | (i1 ? 2 : 0) | (i2 ? 4 : 0) | (i3 ? 8 : 0);
                if (caseIndex == 0) continue; // rien

                if (caseIndex == 15)
                {
                    // toute la cellule = land -> deux triangles
                    int c0 = GetCornerIdx(x, z);
                    int c1 = GetCornerIdx(x + 1, z);
                    int c2 = GetCornerIdx(x + 1, z + 1);
                    int c3 = GetCornerIdx(x, z + 1);
                    AddTopTriangle(topTris, topVerts, c0, c1, c2);
                    AddTopTriangle(topTris, topVerts, c0, c2, c3);
                    continue;
                }

                // cas ambigus diagonaux (5 et 10)
                if (caseIndex == 5 || caseIndex == 10)
                {
                    float centerVal = (m0 + m1 + m2 + m3) * 0.25f;
                    if (centerVal >= islandThreshold)
                    {
                        // remplir le quad des intersections e0,e1,e2,e3
                        int e0 = GetHorizEdgeIdx(x, z);
                        int e1 = GetVertEdgeIdx(x + 1, z);
                        int e2 = GetHorizEdgeIdx(x, z + 1);
                        int e3 = GetVertEdgeIdx(x, z);
                        int[] poly = new int[] { e0, e1, e2, e3 };
                        for (int k = 1; k < poly.Length - 1; k++)
                            AddTopTriangle(topTris, topVerts, poly[0], poly[k], poly[k + 1]);
                    }
                    else
                    {
                        // deux triangles autour des coins 'inside'
                        if (caseIndex == 5) // c0 & c2 inside
                        {
                            int c0 = GetCornerIdx(x, z);
                            int e0 = GetHorizEdgeIdx(x, z);
                            int e3 = GetVertEdgeIdx(x, z);
                            AddTopTriangle(topTris, topVerts, c0, e0, e3);

                            int c2 = GetCornerIdx(x + 1, z + 1);
                            int e2 = GetHorizEdgeIdx(x, z + 1);
                            int e1 = GetVertEdgeIdx(x + 1, z);
                            AddTopTriangle(topTris, topVerts, c2, e2, e1);
                        }
                        else // caseIndex == 10 => c1 & c3 inside
                        {
                            int c1 = GetCornerIdx(x + 1, z);
                            int e1 = GetVertEdgeIdx(x + 1, z);
                            int e0 = GetHorizEdgeIdx(x, z);
                            AddTopTriangle(topTris, topVerts, c1, e1, e0);

                            int c3 = GetCornerIdx(x, z + 1);
                            int e3 = GetVertEdgeIdx(x, z);
                            int e2 = GetHorizEdgeIdx(x, z + 1);
                            AddTopTriangle(topTris, topVerts, c3, e3, e2);
                        }
                    }
                    continue;
                }

                // cas général : construire le polygone (coins intérieurs + intersections)
                List<int> polyIndices = new List<int>(6);
                bool[] inside = new bool[] { i0, i1, i2, i3 };
                for (int corner = 0; corner < 4; corner++)
                {
                    int cx = x + (corner == 1 || corner == 2 ? 1 : 0);
                    int cz = z + (corner >= 2 ? 1 : 0);
                    if (inside[corner])
                    {
                        polyIndices.Add(GetCornerIdx(cx, cz));
                    }

                    int next = (corner + 1) % 4;
                    if (inside[corner] != inside[next])
                    {
                        // intersection sur l'arête corner->next
                        if (corner == 0) // edge bottom between (x,z) -> (x+1,z)
                            polyIndices.Add(GetHorizEdgeIdx(x, z));
                        else if (corner == 1) // edge right between (x+1,z)->(x+1,z+1)
                            polyIndices.Add(GetVertEdgeIdx(x + 1, z));
                        else if (corner == 2) // edge top between (x+1,z+1)->(x,z+1) -> horizontale à z+1 (x->x+1 inverse)
                            polyIndices.Add(GetHorizEdgeIdx(x, z + 1));
                        else // corner == 3 -> left edge between (x,z+1) -> (x,z)
                            polyIndices.Add(GetVertEdgeIdx(x, z));
                    }
                }

                // triangulation par fan depuis le premier vertex (suffisant ici)
                if (polyIndices.Count >= 3)
                {
                    for (int t = 1; t < polyIndices.Count - 1; t++)
                        AddTopTriangle(topTris, topVerts, polyIndices[0], polyIndices[t], polyIndices[t + 1]);
                }
            }
        }

        // 4) construire la liste finale de vertices (top + bottom) et UVs
        List<Vector3> vertices = new List<Vector3>(topVerts);
        List<Vector2> uvs = new List<Vector2>(topVerts.Count);

        // top UVs
        foreach (var v in topVerts)
            uvs.Add(new Vector2(v.x / xSize, v.z / zSize));

        int topCount = topVerts.Count;

        // bottom indices mapping
        int[] bottomIdx = new int[topCount];
        for (int i = 0; i < topCount; i++) bottomIdx[i] = -1;

        // 5) ajouter bottom vertices (un par top vertex)
        for (int i = 0; i < topCount; i++)
        {
            Vector3 topPos = topVerts[i];
            float maskAtPos = SampleMask(vertexMask, topPos.x, topPos.z);
            float blend = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(islandThreshold - shoreFade, islandThreshold + shoreFade, maskAtPos));

            float noise = FractalNoise(topPos.x, topPos.z);
            float bottomDepth = noise * heightMultiplier * maskAtPos;
            float bottomY = -bottomDepth * blend;

            Vector3 bottomPos = new Vector3(topPos.x, bottomY, topPos.z);
            bottomIdx[i] = vertices.Count;
            vertices.Add(bottomPos);
            uvs.Add(new Vector2(topPos.x / xSize, topPos.z / zSize));
        }

        // 6) triangles : top + bottom (inversés) + sides (bords)
        List<int> finalTris = new List<int>();

        // top triangles (indices déjà corrects)
        finalTris.AddRange(topTris);

        // bottom triangles (inverse winding)
        for (int t = 0; t < topTris.Count; t += 3)
        {
            int a = topTris[t], b = topTris[t + 1], c = topTris[t + 2];
            finalTris.Add(bottomIdx[c]);
            finalTris.Add(bottomIdx[b]);
            finalTris.Add(bottomIdx[a]);
        }

        // 7) détecter les arêtes frontières du top mesh (apparaissent une seule fois) et créer les côtés
        var edgeDict = new Dictionary<long, (int count, int a, int b)>();
        void AddEdgeForDict(int va, int vb)
        {
            int min = Mathf.Min(va, vb);
            int max = Mathf.Max(va, vb);
            long key = ((long)min << 32) | (uint)max;
            if (!edgeDict.TryGetValue(key, out var val))
            {
                edgeDict[key] = (1, va, vb);
            }
            else
            {
                edgeDict[key] = (val.count + 1, val.a, val.b);
            }
        }

        for (int t = 0; t < topTris.Count; t += 3)
        {
            int a = topTris[t], b = topTris[t + 1], c = topTris[t + 2];
            AddEdgeForDict(a, b);
            AddEdgeForDict(b, c);
            AddEdgeForDict(c, a);
        }

        foreach (var kv in edgeDict)
        {
            if (kv.Value.count != 1) continue;
            int a = kv.Value.a;
            int b = kv.Value.b;
            if (a < 0 || b < 0) continue;
            int ba = bottomIdx[a];
            int bb = bottomIdx[b];
            if (ba < 0 || bb < 0) continue;

            // Winding inversé (par rapport à l'état précédent)
            finalTris.Add(a); finalTris.Add(bb); finalTris.Add(b);
            finalTris.Add(a); finalTris.Add(ba); finalTris.Add(bb);
        }

        // 8) assignation au mesh
        mesh.Clear();
        var vertsArray = vertices.ToArray();
        mesh.vertices = vertsArray;
        mesh.triangles = finalTris.ToArray();

        // recalculer les UVs à partir des positions (couvre top + sides)
        Vector2[] uvsArray = new Vector2[vertsArray.Length];
        for (int vi = 0; vi < vertsArray.Length; vi++)
            uvsArray[vi] = new Vector2(vertsArray[vi].x / (float)xSize, vertsArray[vi].z / (float)zSize);

        mesh.uv = uvsArray;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshCollider>().sharedMesh = mesh;
        Physics.SyncTransforms();
        OnIslandGenerated?.Invoke();
    }

    // bilinear sampling du mask (pour positions non-entières)
    float SampleMask(float[,] mask, float fx, float fz)
    {
        // clamp
        fx = Mathf.Clamp(fx, 0f, xSize);
        fz = Mathf.Clamp(fz, 0f, zSize);

        int ix = Mathf.FloorToInt(fx);
        int iz = Mathf.FloorToInt(fz);

        if (ix >= xSize) ix = xSize - 1;
        if (iz >= zSize) iz = zSize - 1;
        float sx = fx - ix;
        float sz = fz - iz;

        float m00 = mask[ix, iz];
        float m10 = mask[ix + 1, iz];
        float m01 = mask[ix, iz + 1];
        float m11 = mask[ix + 1, iz + 1];

        float mx0 = Mathf.Lerp(m00, m10, sx);
        float mx1 = Mathf.Lerp(m01, m11, sx);
        return Mathf.Lerp(mx0, mx1, sz);
    }

    // (optionnel) moyenne simple pour lisser le mask
    float[,] SmoothMask(float[,] mask, int w, int h, int passes)
    {
        float[,] cur = mask;
        float[,] tmp = new float[w, h];
        int[] dx = new int[] { -1, 0, 1 };
        int[] dz = new int[] { -1, 0, 1 };
        for (int p = 0; p < passes; p++)
        {
            for (int z = 0; z < h; z++)
            {
                for (int x = 0; x < w; x++)
                {
                    float sum = 0f;
                    int cnt = 0;
                    foreach (int ox in dx)
                        foreach (int oz in dz)
                        {
                            int nx = x + ox;
                            int nz = z + oz;
                            if (nx >= 0 && nx < w && nz >= 0 && nz < h)
                            {
                                sum += cur[nx, nz];
                                cnt++;
                            }
                        }
                    tmp[x, z] = sum / cnt;
                }
            }
            // swap
            var swap = cur;
            cur = tmp;
            tmp = swap;
        }
        return cur;
    }

    // masque pour donner une forme d'île plus naturelle (multi-îles)
    float GetIslandMask(int x, int z)
    {
        float mask = 0f;

        foreach (var center in islandCenters)
        {
            float dx = x - center.x;
            float dz = z - center.y;
            float distance = Mathf.Sqrt(dx * dx + dz * dz) / islandRadius;

            float shapeNoise = Mathf.PerlinNoise((x + center.x) * 0.02f, (z + center.y) * 0.02f);
            float island = Mathf.Clamp01(1 - distance * (0.8f + shapeNoise));

            mask = Mathf.Max(mask, island);
        }

        return mask;
    }

    // ancienne méthode conservée si nécessaire
    void AddSide(System.Collections.Generic.List<int> triangles, int topA, int topB)
    {
        int bottomA = topA + vertCount;
        int bottomB = topB + vertCount;

        triangles.Add(topB);
        triangles.Add(bottomB);
        triangles.Add(topA);

        triangles.Add(topA);
        triangles.Add(bottomB);
        triangles.Add(bottomA);

        triangles.Add(bottomB);
        triangles.Add(topB);
        triangles.Add(topA);

        triangles.Add(bottomA);
        triangles.Add(bottomB);
        triangles.Add(topA);
    }
}