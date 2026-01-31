using UnityEngine;

public static class MountainMeshGenerator
{
    /// <summary>
    /// Generates a mountain strip mesh with barycentric coordinates baked into vertex colors.
    /// Mesh local space: X from 0 to width, Z from 0 to length, Y = height from noise.
    /// Heights fade to 0 near X=0 (road edge) so mountains rise from the road boundary.
    /// </summary>
    public static Mesh Generate(int resX, int resZ, float width, float length,
        float heightMax, float noiseScale, float noiseSeed, float worldZStart, Mesh reuse = null)
    {
        Mesh mesh = reuse != null ? reuse : new Mesh();
        mesh.Clear();
        mesh.name = "MountainSection";

        int quadCount = resX * resZ;
        int triCount = quadCount * 2;
        int vertCount = triCount * 3; // duplicated vertices for barycentric coords

        var vertices = new Vector3[vertCount];
        var colors = new Color[vertCount];
        var triangles = new int[vertCount];

        float stepX = width / resX;
        float stepZ = length / resZ;

        int vi = 0;

        for (int z = 0; z < resZ; z++)
        {
            for (int x = 0; x < resX; x++)
            {
                float x0 = x * stepX;
                float x1 = (x + 1) * stepX;
                float z0 = z * stepZ;
                float z1 = (z + 1) * stepZ;

                float wz0 = z0 + worldZStart;
                float wz1 = z1 + worldZStart;

                Vector3 v00 = new Vector3(x0, GetHeight(x0, wz0, heightMax, noiseScale, noiseSeed), z0);
                Vector3 v10 = new Vector3(x1, GetHeight(x1, wz0, heightMax, noiseScale, noiseSeed), z0);
                Vector3 v01 = new Vector3(x0, GetHeight(x0, wz1, heightMax, noiseScale, noiseSeed), z1);
                Vector3 v11 = new Vector3(x1, GetHeight(x1, wz1, heightMax, noiseScale, noiseSeed), z1);

                // Triangle 1: v00, v10, v01
                vertices[vi] = v00; colors[vi] = new Color(1, 0, 0); triangles[vi] = vi; vi++;
                vertices[vi] = v10; colors[vi] = new Color(0, 1, 0); triangles[vi] = vi; vi++;
                vertices[vi] = v01; colors[vi] = new Color(0, 0, 1); triangles[vi] = vi; vi++;

                // Triangle 2: v10, v11, v01
                vertices[vi] = v10; colors[vi] = new Color(1, 0, 0); triangles[vi] = vi; vi++;
                vertices[vi] = v11; colors[vi] = new Color(0, 1, 0); triangles[vi] = vi; vi++;
                vertices[vi] = v01; colors[vi] = new Color(0, 0, 1); triangles[vi] = vi; vi++;
            }
        }

        mesh.vertices = vertices;
        mesh.colors = colors;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();

        return mesh;
    }

    static float GetHeight(float localX, float worldZ, float heightMax, float noiseScale, float noiseSeed)
    {
        // Fade from 0 at road edge (localX=0) to full at fadeDistance
        float fadeDistance = 8f;
        float fade = Mathf.SmoothStep(0f, 1f, localX / fadeDistance);

        // Multi-octave Perlin noise for natural-looking terrain
        float nx = localX * noiseScale + noiseSeed;
        float nz = worldZ * noiseScale + noiseSeed * 0.7f;

        float h = Mathf.PerlinNoise(nx, nz);
        h += 0.5f * Mathf.PerlinNoise(nx * 2.1f, nz * 2.1f);
        h += 0.25f * Mathf.PerlinNoise(nx * 4.3f, nz * 4.3f);
        h /= 1.75f; // normalize to roughly [0, 1]

        return h * heightMax * fade;
    }
}
