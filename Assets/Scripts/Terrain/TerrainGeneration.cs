using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class TerrainGeneration : MonoBehaviour
{
    [Header("Size")]
    [SerializeField] int xSize = 400;
    [SerializeField] int zSize = 400;

    [Header("Noise")]
    [SerializeField] float noiseScale = 0.03f;
    [SerializeField] float heightMultiplier = 100f;

    [Header("Island Shape")]
    [SerializeField] float islandThreshold = 0.05f;

    private Mesh mesh;
    private int vertCount;

    void Start()
    {
        mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        GetComponent<MeshFilter>().mesh = mesh;

        GenerateIsland();
    }

    void GenerateIsland()
    {
        vertCount = (xSize + 1) * (zSize + 1);

        Vector3[] vertices = new Vector3[vertCount * 2];

        // Liste dynamique pour éviter erreurs de taille
        System.Collections.Generic.List<int> triangles = new System.Collections.Generic.List<int>();

        // =========================
        // VERTICES
        // =========================
        int i = 0;
        for (int z = 0; z <= zSize; z++)
        {
            for (int x = 0; x <= xSize; x++)
            {
                float mask = GetIslandMask(x, z);
                float noise = Mathf.PerlinNoise(x * noiseScale, z * noiseScale);

                float bottomY = -mask * noise * heightMultiplier;

                // TOP (légèrement ajusté pour éviter effet trop plat)
                float topY = mask > islandThreshold ? 0f : 0f;

                vertices[i] = new Vector3(x, topY, z);
                vertices[i + vertCount] = new Vector3(x, bottomY, z);

                i++;
            }
        }

        // =========================
        // TOP FACE
        // =========================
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

        // =========================
        // BOTTOM FACE (inversé)
        // =========================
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

        // =========================
        // SIDES (simple version)
        // =========================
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

                // check voisins pour créer des bords uniquement si nécessaire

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

        // =========================
        // APPLY MESH
        // =========================
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();

        GetComponent<MeshCollider>().sharedMesh = mesh;
    }

    // =========================
    // SIDE GENERATION
    // =========================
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
    }

    // =========================
    // ISLAND MASK
    // =========================
    float GetIslandMask(int x, int z)
    {
        float centerX = xSize / 2f;
        float centerZ = zSize / 2f;

        float dx = x - centerX;
        float dz = z - centerZ;

        float distance = Mathf.Sqrt(dx * dx + dz * dz) / (xSize / 2f);

        float shapeNoise = Mathf.PerlinNoise((x + 1000) * 0.01f, (z + 1000) * 0.01f);

        return Mathf.Clamp01(1 - distance * (0.7f + shapeNoise));
    }
}