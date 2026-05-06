using UnityEngine;
using System;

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

    private Vector2[] islandCenters;

    [Header("Connections and distances")]
    [SerializeField] float minDistanceBetweenIslands = 60f;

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
        vertCount = (xSize + 1) * (zSize + 1);

        Vector3[] vertices = new Vector3[vertCount * 2];
        System.Collections.Generic.List<int> triangles = new System.Collections.Generic.List<int>();

        int i = 0;
        for (int z = 0; z <= zSize; z++)
        {
            for (int x = 0; x <= xSize; x++)
            {
                float mask = GetIslandMask(x, z);
                float noise = FractalNoise(x, z);

                float bottomY = -mask * noise * heightMultiplier;
                float topY = mask > islandThreshold ? 0f : 0f;

                vertices[i] = new Vector3(x, topY, z);
                vertices[i + vertCount] = new Vector3(x, bottomY, z);

                i++;
            }
        }

        // face supérieure
        for (int z = 0; z < zSize; z++)
        {
            for (int x = 0; x < xSize; x++)
            {
                int v = z * (xSize + 1) + x;

                float m1 = GetIslandMask(x, z);
                float m2 = GetIslandMask(x + 1, z);
                float m3 = GetIslandMask(x, z + 1);
                float m4 = GetIslandMask(x + 1, z + 1);

                if (m1 < islandThreshold && m2 < islandThreshold && m3 < islandThreshold && m4 < islandThreshold)
                    continue;

                triangles.Add(v);
                triangles.Add(v + xSize + 1);
                triangles.Add(v + 1);

                triangles.Add(v + 1);
                triangles.Add(v + xSize + 1);
                triangles.Add(v + xSize + 2);
            }
        }

        // bas de l'île
        for (int z = 0; z < zSize; z++)
        {
            for (int x = 0; x < xSize; x++)
            {
                int v = z * (xSize + 1) + x;

                float m1 = GetIslandMask(x, z);
                float m2 = GetIslandMask(x + 1, z);
                float m3 = GetIslandMask(x, z + 1);
                float m4 = GetIslandMask(x + 1, z + 1);

                if (m1 < islandThreshold && m2 < islandThreshold && m3 < islandThreshold && m4 < islandThreshold)
                    continue;

                int vb = v + vertCount;

                triangles.Add(vb);
                triangles.Add(vb + 1);
                triangles.Add(vb + xSize + 1);

                triangles.Add(vb + 1);
                triangles.Add(vb + xSize + 2);
                triangles.Add(vb + xSize + 1);
            }
        }

        for (int z = 0; z < zSize; z++)
        {
            for (int x = 0; x < xSize; x++)
            {
                int v = z * (xSize + 1) + x;

                float m1 = GetIslandMask(x, z);
                float m2 = GetIslandMask(x + 1, z);
                float m3 = GetIslandMask(x, z + 1);
                float m4 = GetIslandMask(x + 1, z + 1);

                bool isLand = (m1 >= islandThreshold || m2 >= islandThreshold || m3 >= islandThreshold || m4 >= islandThreshold);

                if (!isLand) continue;

                // FRONT
                if (z == 0 || GetIslandMask(x, z - 1) < islandThreshold)
                    AddSide(triangles, v, v + 1);

                // BACK
                if (z == zSize - 1 || GetIslandMask(x, z + 2) < islandThreshold)
                    AddSide(triangles, v + xSize + 1, v + xSize + 2);

                // LEFT
                if (x == 0 || GetIslandMask(x - 1, z) < islandThreshold)
                    AddSide(triangles, v, v + xSize + 1);

                // RIGHT
                if (x == xSize - 1 || GetIslandMask(x + 2, z) < islandThreshold)
                    AddSide(triangles, v + 1, v + xSize + 2);
            }
        }

        Vector2[] uvs = new Vector2[vertices.Length];

        for (int z = 0; z <= zSize; z++)
        {
            for (int x = 0; x <= xSize; x++)
            {
                int index = z * (xSize + 1) + x;

                Vector2 uv = new Vector2((float)x / xSize, (float)z / zSize);

                // TOP
                uvs[index] = uv;

                // BOTTOM
                uvs[index + vertCount] = uv;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs;
        mesh.RecalculateNormals();

        GetComponent<MeshCollider>().sharedMesh = mesh;
        Physics.SyncTransforms();
        OnIslandGenerated?.Invoke();
    }

    void AddSide(System.Collections.Generic.List<int> triangles, int topA, int topB)
    {
        int bottomA = topA + vertCount;
        int bottomB = topB + vertCount;

        // triangle 1
        triangles.Add(topB);
        triangles.Add(bottomB);
        triangles.Add(topA);

        // triangle 2
        triangles.Add(topA);
        triangles.Add(bottomB);
        triangles.Add(bottomA);

        // faces doubles pour le culling
        triangles.Add(bottomB);
        triangles.Add(topB);
        triangles.Add(topA);

        triangles.Add(bottomA);
        triangles.Add(bottomB);
        triangles.Add(topA);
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
}