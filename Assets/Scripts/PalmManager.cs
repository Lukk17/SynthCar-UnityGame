using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

[ExecuteInEditMode]
public class PalmManager : MonoBehaviour
{
    [SerializeField] private Transform car;
    [SerializeField] private string carName = "SynthwaveCar";
    [SerializeField] private Material silhouetteMaterial;
    [SerializeField] private GameObject[] palmPrefabs;

    [Header("Section Layout")]
    [SerializeField] private float sectionLength = 200f;
    [SerializeField] private int sectionsAhead = 5;
    [SerializeField] private int sectionsBehind = 1;
    [SerializeField] private float treeSpacing = 10f;

    [Header("Positioning")]
    [SerializeField] private float leftRowX = -25f;
    [SerializeField] private float rightRowX = 25f;

    [Header("Tree Variation")]
    [SerializeField] private float minHeight = 15f;
    [SerializeField] private float maxHeight = 25f;

    private List<PalmSection> sections = new List<PalmSection>();
    private float totalZOffset;
    private int randomSeed = 12345;

    struct PalmSection
    {
        public List<GameObject> trees;
        public int worldIndex;
    }

    void OnEnable()
    {
        CarMovement.OnRecenter += HandleRecenter;
    }

    void OnDisable()
    {
        CarMovement.OnRecenter -= HandleRecenter;
    }

    void Start()
    {
        if (palmPrefabs == null || palmPrefabs.Length == 0)
        {
            Debug.LogWarning("PalmManager: No palm prefabs assigned, disabling.");
            enabled = false;
            return;
        }

        // Auto-find car if not assigned
        if (car == null && !string.IsNullOrEmpty(carName))
        {
            GameObject carObj = GameObject.Find(carName);
            if (carObj != null)
                car = carObj.transform;
        }

        if (car == null)
        {
            Debug.LogWarning("PalmManager: Car not found, disabling.");
            enabled = false;
            return;
        }

        int carSection = Mathf.FloorToInt((car.position.z + totalZOffset) / sectionLength);
        int firstIndex = carSection - sectionsBehind;
        int poolSize = sectionsBehind + sectionsAhead + 1;

        for (int i = 0; i < poolSize; i++)
        {
            int worldIdx = firstIndex + i;
            sections.Add(CreateSection(worldIdx));
        }
    }

    void Update()
    {
        if (car == null || sections.Count == 0) return;

        int carSection = Mathf.FloorToInt((car.position.z + totalZOffset) / sectionLength);
        int neededFirst = carSection - sectionsBehind;

        // Recycle rear sections to front as car moves forward
        while (sections[0].worldIndex < neededFirst)
        {
            RecycleRearToFront();
        }
    }

    void HandleRecenter(float offset)
    {
        totalZOffset += offset;
        Vector3 shift = new Vector3(0, 0, offset);

        foreach (var section in sections)
        {
            foreach (var tree in section.trees)
            {
                if (tree != null)
                    tree.transform.position -= shift;
            }
        }
    }

    PalmSection CreateSection(int worldIndex)
    {
        var section = new PalmSection
        {
            trees = new List<GameObject>(),
            worldIndex = worldIndex
        };

        float worldZStart = worldIndex * sectionLength;
        int treesPerSection = Mathf.FloorToInt(sectionLength / treeSpacing);

        // Use deterministic random based on world index for consistent regeneration
        System.Random rng = new System.Random(randomSeed + worldIndex);

        for (int i = 0; i < treesPerSection; i++)
        {
            float localZ = i * treeSpacing;
            float sceneZ = worldZStart + localZ - totalZOffset;

            // Left tree
            section.trees.Add(CreateTree(leftRowX, sceneZ, rng));
            // Right tree
            section.trees.Add(CreateTree(rightRowX, sceneZ, rng));
        }

        return section;
    }

    GameObject CreateTree(float x, float z, System.Random rng)
    {
        // Random prefab selection
        int prefabIndex = rng.Next(palmPrefabs.Length);
        GameObject prefab = palmPrefabs[prefabIndex];

        GameObject tree = Instantiate(prefab, transform);
        tree.name = $"Palm_{x:F0}_{z:F0}";

        // Position
        tree.transform.position = new Vector3(x, 0f, z);

        // Random Y rotation
        float yRotation = (float)(rng.NextDouble() * 360.0);
        tree.transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

        // Random height scale (assuming prefab base height ~20m, adjust scale accordingly)
        float targetHeight = minHeight + (float)(rng.NextDouble() * (maxHeight - minHeight));
        float scaleFactor = targetHeight / 20f; // Assuming base prefab is ~20m
        tree.transform.localScale = Vector3.one * scaleFactor;

        // Apply silhouette material to all renderers
        if (silhouetteMaterial != null)
        {
            var renderers = tree.GetComponentsInChildren<Renderer>();
            foreach (var renderer in renderers)
            {
                var materials = new Material[renderer.sharedMaterials.Length];
                for (int i = 0; i < materials.Length; i++)
                    materials[i] = silhouetteMaterial;
                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

        return tree;
    }

    void RecycleRearToFront()
    {
        PalmSection rear = sections[0];
        sections.RemoveAt(0);

        // Destroy old trees
        foreach (var tree in rear.trees)
        {
            if (tree != null)
            {
                if (Application.isPlaying)
                    Destroy(tree);
                else
                    DestroyImmediate(tree);
            }
        }

        // Create new section at front
        int newWorldIndex = sections[sections.Count - 1].worldIndex + 1;
        sections.Add(CreateSection(newWorldIndex));
    }

    void OnDestroy()
    {
        foreach (var section in sections)
        {
            foreach (var tree in section.trees)
            {
                if (tree != null)
                {
                    if (Application.isPlaying)
                        Destroy(tree);
                    else
                        DestroyImmediate(tree);
                }
            }
        }
        sections.Clear();
    }
}
