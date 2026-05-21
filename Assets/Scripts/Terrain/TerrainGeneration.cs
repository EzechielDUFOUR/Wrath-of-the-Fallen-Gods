using UnityEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics; // pour Stopwatch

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
    [SerializeField] float shapeNoiseScale = 0.02f;

    [Header("Islands")]
    [SerializeField] int islandCount = 5;
    [SerializeField] float islandRadius = 50f;

    [Header("Shore Smoothing")]
    [SerializeField] float shoreFade = 0.03f;

    [Header("Normal Smoothing")]
    [SerializeField] float normalStrength = 2f;

    private Vector2[] islandCenters;

    [Header("Connections and distances")]
    [SerializeField] float minDistanceBetweenIslands = 60f;

    [Header("Pruning")]
    [SerializeField] int minIslandCellSize = 60;

    public Action OnIslandGenerated;
    public int XSize => xSize;
    public int ZSize => zSize;

    public float GetIslandMaskPublic(int x, int z) => GetIslandMask(x, z);

    private Mesh mesh;
    private MeshFilter meshFilter;
    private MeshCollider meshCollider;
    private int vertCount;

    // helper pour l'étape 8 (tri d'arêtes)
    private struct EdgeEntry { public int min, max, a, b; public EdgeEntry(int a, int b) { this.a = a; this.b = b; if (a < b) { min = a; max = b; } else { min = b; max = a; } } }
    private class EdgeEntryComparer : IComparer<EdgeEntry> { public static readonly EdgeEntryComparer Instance = new EdgeEntryComparer(); public int Compare(EdgeEntry x, EdgeEntry y) { int c = x.min - y.min; return c != 0 ? c : (x.max - y.max); } }

    void Start()
    {
        if (xSize <= 0 || zSize <= 0)
        {
            UnityEngine.Debug.LogError("xSize and zSize must be > 0");
            return;
        }

        Stopwatch totalWatch = Stopwatch.StartNew();

        meshFilter = GetComponent<MeshFilter>();
        meshCollider = GetComponent<MeshCollider>();

        mesh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        meshFilter.mesh = mesh;

        // génération des centres d'îles (éviter sqrt répétées)
        islandCenters = new Vector2[Math.Max(0, islandCount)];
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
                    if ((pos - islandCenters[j]).sqrMagnitude < minDistanceBetweenIslands * minDistanceBetweenIslands)
                    {
                        valid = false;
                        break;
                    }
                }
            } while (!valid);

            islandCenters[i] = pos;
        }

        GenerateIsland();

        totalWatch.Stop();
        UnityEngine.Debug.Log($"[TOTAL] Processus global terminé en : {totalWatch.ElapsedMilliseconds} ms");
    }

    float FractalNoise(float x, float z)
    {
        float total = 0f;
        float frequency = 1f;
        float amplitude = 1f;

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
        var stepWatch = new Stopwatch();
        vertCount = (xSize + 1) * (zSize + 1);

        // ========== 1) vertexMask ==========
        stepWatch.Start();
        float[,] vertexMask = new float[xSize + 1, zSize + 1];
        for (int zz = 0; zz <= zSize; zz++)
        {
            for (int xx = 0; xx <= xSize; xx++)
            {
                float shapeNoise = Mathf.PerlinNoise(xx * shapeNoiseScale, zz * shapeNoiseScale);
                float mask = 0f;
                for (int i = 0; i < islandCenters.Length; i++)
                {
                    var center = islandCenters[i];
                    float dx = xx - center.x;
                    float dz = zz - center.y;
                    float distance = Mathf.Sqrt(dx * dx + dz * dz) / islandRadius;
                    float island = Mathf.Clamp01(1f - distance * (0.8f + shapeNoise));
                    if (island > mask) mask = island;
                }
                vertexMask[xx, zz] = mask;
            }
        }
        stepWatch.Stop();
        UnityEngine.Debug.Log($"Étape 1 [Calcul Vertex Mask] : {stepWatch.ElapsedMilliseconds} ms");

        // ========== 2) cell occupancy ==========
        stepWatch.Restart();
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
        stepWatch.Stop();
        UnityEngine.Debug.Log($"Étape 2 [Cell Occupancy] : {stepWatch.ElapsedMilliseconds} ms");

        // ========== 3) flood-fill ==========
        stepWatch.Restart();
        int[,] compIndex = new int[xSize, zSize];
        for (int cx = 0; cx < xSize; cx++)
            for (int cz = 0; cz < zSize; cz++)
                compIndex[cx, cz] = -1;

        List<int> compSizes = new List<int>();
        Vector2Int[] dirs = new Vector2Int[] {
            new Vector2Int(1,0), new Vector2Int(-1,0), new Vector2Int(0,1), new Vector2Int(0,-1)
        };

        int compId = 0;
        var q = new Queue<Vector2Int>(); // réutilisable
        for (int cz = 0; cz < zSize; cz++)
        {
            for (int cx = 0; cx < xSize; cx++)
            {
                if (!cellLand[cx, cz] || compIndex[cx, cz] != -1) continue;
                int size = 0;
                q.Clear();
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
        stepWatch.Stop();
        UnityEngine.Debug.Log($"Étape 3 [Flood-Fill / Composantes] : {stepWatch.ElapsedMilliseconds} ms");

        // ========== 4) pruning ==========
        stepWatch.Restart();
        if (compId > 0)
        {
            List<int> order = new List<int>(compId);
            for (int i = 0; i < compId; i++) order.Add(i);
            order.Sort((a, b) => compSizes[b].CompareTo(compSizes[a])); // décroissant

            bool[] keepComp = new bool[compId];
            for (int i = 0; i < order.Count; i++)
                keepComp[order[i]] = (i < islandCount);

            // s'assurer de garder au moins la plus grande
            keepComp[order[0]] = true;

            // enlever les composantes trop petites (sauf la plus grande)
            for (int i = 0; i < compId; i++)
            {
                if (!keepComp[i]) continue;
                if (i == order[0]) continue;
                if (compSizes[i] < minIslandCellSize) keepComp[i] = false;
            }

            // appliquer au vertexMask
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
        stepWatch.Stop();
        UnityEngine.Debug.Log($"Étape 4 [Pruning / Nettoyage] : {stepWatch.ElapsedMilliseconds} ms");

        // ========== 5) préparation des caches d'indices (initial -1) ==========
        stepWatch.Restart();
        int[,] horizEdgeIdx = new int[xSize, zSize + 1];
        int[,] vertEdgeIdx = new int[xSize + 1, zSize];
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

        // listes pour top mesh (création paresseuse)
        List<Vector3> topVerts = new List<Vector3>(Mathf.Max(1024, (xSize * zSize) / 8));
        List<int> topTris = new List<int>(Mathf.Max(2048, xSize * zSize));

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
            int id = horizEdgeIdx[ex, ez];
            if (id != -1) return id;
            float mA = vertexMask[ex, ez];
            float mB = vertexMask[ex + 1, ez];
            float denom = mB - mA;
            float t = (Mathf.Abs(denom) < 1e-6f) ? 0.5f : Mathf.Clamp01((islandThreshold - mA) / denom);
            Vector3 p = new Vector3(ex + t, 0f, ez);
            id = topVerts.Count;
            topVerts.Add(p);
            horizEdgeIdx[ex, ez] = id;
            return id;
        }

        int GetVertEdgeIdx(int ex, int ez)
        {
            int id = vertEdgeIdx[ex, ez];
            if (id != -1) return id;
            float mA = vertexMask[ex, ez];
            float mB = vertexMask[ex, ez + 1];
            float denom = mB - mA;
            float t = (Mathf.Abs(denom) < 1e-6f) ? 0.5f : Mathf.Clamp01((islandThreshold - mA) / denom);
            Vector3 p = new Vector3(ex, 0f, ez + t);
            id = topVerts.Count;
            topVerts.Add(p);
            vertEdgeIdx[ex, ez] = id;
            return id;
        }

        void AddTopTriangle(List<int> tris, List<Vector3> verts, int a, int b, int c)
        {
            Vector3 va = verts[a], vb = verts[b], vc = verts[c];
            Vector3 cross = Vector3.Cross(vb - va, vc - va);
            if (cross.y < 0f) { tris.Add(a); tris.Add(c); tris.Add(b); }
            else { tris.Add(a); tris.Add(b); tris.Add(c); }
        }

        stepWatch.Stop();
        UnityEngine.Debug.Log($"Étape 5 [Init caches indices] : {stepWatch.ElapsedMilliseconds} ms");

        // ========== 6) marching squares (création paresseuse des sommets) ==========
        stepWatch.Restart();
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
                if (caseIndex == 0) continue;

                if (caseIndex == 15)
                {
                    int c0 = GetCornerIdx(x, z);
                    int c1 = GetCornerIdx(x + 1, z);
                    int c2 = GetCornerIdx(x + 1, z + 1);
                    int c3 = GetCornerIdx(x, z + 1);
                    AddTopTriangle(topTris, topVerts, c0, c1, c2);
                    AddTopTriangle(topTris, topVerts, c0, c2, c3);
                    continue;
                }

                if (caseIndex == 5 || caseIndex == 10)
                {
                    float centerVal = (m0 + m1 + m2 + m3) * 0.25f;
                    if (centerVal >= islandThreshold)
                    {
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
                        if (caseIndex == 5)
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
                        else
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

                List<int> polyIndices = new List<int>(6);
                bool[] inside = new bool[] { i0, i1, i2, i3 };
                for (int corner = 0; corner < 4; corner++)
                {
                    int cx = x + (corner == 1 || corner == 2 ? 1 : 0);
                    int cz = z + (corner >= 2 ? 1 : 0);
                    if (inside[corner]) polyIndices.Add(GetCornerIdx(cx, cz));

                    int next = (corner + 1) % 4;
                    if (inside[corner] != inside[next])
                    {
                        if (corner == 0) polyIndices.Add(GetHorizEdgeIdx(x, z));
                        else if (corner == 1) polyIndices.Add(GetVertEdgeIdx(x + 1, z));
                        else if (corner == 2) polyIndices.Add(GetHorizEdgeIdx(x, z + 1));
                        else polyIndices.Add(GetVertEdgeIdx(x, z));
                    }
                }

                if (polyIndices.Count >= 3)
                {
                    for (int t = 1; t < polyIndices.Count - 1; t++)
                        AddTopTriangle(topTris, topVerts, polyIndices[0], polyIndices[t], polyIndices[t + 1]);
                }
            }
        }
        stepWatch.Stop();
        UnityEngine.Debug.Log($"Étape 6 [Génération des polygones] : {stepWatch.ElapsedMilliseconds} ms");

        // ========== 7) bottom vertices ==========
        stepWatch.Restart();
        List<Vector3> vertices = new List<Vector3>(topVerts.Count * 2);
        List<Vector2> uvs = new List<Vector2>(topVerts.Count * 2);
        vertices.AddRange(topVerts);
        for (int i = 0; i < topVerts.Count; i++)
            uvs.Add(new Vector2(topVerts[i].x / xSize, topVerts[i].z / zSize));

        int topCount = topVerts.Count;
        int[] bottomIdx = new int[topCount];
        for (int i = 0; i < topCount; i++) bottomIdx[i] = -1;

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
        stepWatch.Stop();
        UnityEngine.Debug.Log($"Étape 7 [Calcul Fond (Noise & Profils)] : {stepWatch.ElapsedMilliseconds} ms");

        // ========== 8) arêtes frontières + côtés (optimisé, top smooth preserved) ==========
        stepWatch.Restart();
        int triangleInts = topTris.Count; // nombre d'entiers (3 * triangles)
        EdgeEntry[] edges = new EdgeEntry[triangleInts];
        int ei = 0;
        for (int t = 0; t < triangleInts; t += 3)
        {
            int a = topTris[t], b = topTris[t + 1], c = topTris[t + 2];
            edges[ei++] = new EdgeEntry(a, b);
            edges[ei++] = new EdgeEntry(b, c);
            edges[ei++] = new EdgeEntry(c, a);
        }

        Array.Sort(edges, EdgeEntryComparer.Instance);

        int boundaryCount = 0;
        for (int idx = 0; idx < edges.Length;)
        {
            int j = idx + 1;
            while (j < edges.Length && edges[j].min == edges[idx].min && edges[j].max == edges[idx].max) j++;
            if (j - idx == 1) boundaryCount++;
            idx = j;
        }

        List<int> finalTris = new List<int>(triangleInts * 2 + boundaryCount * 6);
        finalTris.AddRange(topTris);

        // bottom triangles (reverse winding)
        for (int t = 0; t < triangleInts; t += 3)
        {
            int a = topTris[t], b = topTris[t + 1], c = topTris[t + 2];
            finalTris.Add(bottomIdx[c]);
            finalTris.Add(bottomIdx[b]);
            finalTris.Add(bottomIdx[a]);
        }

        // pour préserver top smooth : dupliquer les sommets top utilisés par les côtés
        int[] sideTopIdx = new int[topCount];
        for (int i = 0; i < topCount; i++) sideTopIdx[i] = -1;

        for (int idx = 0; idx < edges.Length;)
        {
            int j = idx + 1;
            while (j < edges.Length && edges[j].min == edges[idx].min && edges[j].max == edges[idx].max) j++;
            if (j - idx == 1)
            {
                int a = edges[idx].a;
                int b = edges[idx].b;
                int ba = bottomIdx[a];
                int bb = bottomIdx[b];
                if (ba >= 0 && bb >= 0)
                {
                    int sideA = sideTopIdx[a];
                    if (sideA == -1)
                    {
                        sideA = vertices.Count;
                        vertices.Add(topVerts[a]);
                        uvs.Add(new Vector2(topVerts[a].x / xSize, topVerts[a].z / zSize));
                        sideTopIdx[a] = sideA;
                    }
                    int sideB = sideTopIdx[b];
                    if (sideB == -1)
                    {
                        sideB = vertices.Count;
                        vertices.Add(topVerts[b]);
                        uvs.Add(new Vector2(topVerts[b].x / xSize, topVerts[b].z / zSize));
                        sideTopIdx[b] = sideB;
                    }

                    finalTris.Add(sideA); finalTris.Add(bb); finalTris.Add(sideB);
                    finalTris.Add(sideA); finalTris.Add(ba); finalTris.Add(bb);
                }
            }
            idx = j;
        }
        stepWatch.Stop();
        UnityEngine.Debug.Log($"Étape 8 [Calcul des Côtés / Falaises] : {stepWatch.ElapsedMilliseconds} ms");

        // ========== 9) assignation mesh ==========
        stepWatch.Restart();
        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetTriangles(finalTris, 0);
        mesh.SetUVs(0, uvs);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshCollider.sharedMesh = mesh;
        Physics.SyncTransforms();
        stepWatch.Stop();
        UnityEngine.Debug.Log($"Étape 9 [Envoi du Mesh & Collider à Unity] : {stepWatch.ElapsedMilliseconds} ms");

        OnIslandGenerated?.Invoke();
    }

    // bilinear sampling du mask (pour positions non-entieres)
    float SampleMask(float[,] mask, float fx, float fz)
    {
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

    float GetIslandMask(int x, int z)
    {
        float mask = 0f;

        foreach (var center in islandCenters)
        {
            float dx = x - center.x;
            float dz = z - center.y;
            float distance = Mathf.Sqrt(dx * dx + dz * dz) / islandRadius;

            float shapeNoise = Mathf.PerlinNoise((x) * shapeNoiseScale, (z) * shapeNoiseScale);
            float island = Mathf.Clamp01(1 - distance * (0.8f + shapeNoise));

            mask = Mathf.Max(mask, island);
        }

        return mask;
    }
}