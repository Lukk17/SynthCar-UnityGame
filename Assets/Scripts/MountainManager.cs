using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

[ExecuteInEditMode]
public class MountainManager : MonoBehaviour
{
    [SerializeField] private Transform car;
    [SerializeField] private string carName = "SynthwaveCar";
    [SerializeField] private Material mountainMaterial;

    [Header("Section Layout")]
    [SerializeField] private float sectionLength = 200f;
    [SerializeField] private int sectionsAhead = 5;
    [SerializeField] private int sectionsBehind = 1;
    [SerializeField] private float roadHalfWidth = 87f; // Road edge at 12m + 75m gap

    [Header("Mountain Geometry")]
    [SerializeField] private float mountainWidth = 60f;
    [SerializeField] private float heightMax = 30f;
    [SerializeField] private float noiseScale = 0.03f;
    [SerializeField] private int resolutionX = 24;
    [SerializeField] private int resolutionZ = 40;

    private List<SectionData> leftSections = new List<SectionData>();
    private List<SectionData> rightSections = new List<SectionData>();
    private float totalZOffset;
    private const float NoiseSeedLeft = 42f;
    private const float NoiseSeedRight = 137f;

    struct SectionData
    {
        public GameObject go;
        public Mesh mesh;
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
        // Auto-find car if not assigned
        if (car == null && !string.IsNullOrEmpty(carName))
        {
            GameObject carObj = GameObject.Find(carName);
            if (carObj != null)
                car = carObj.transform;
        }

        if (car == null)
        {
            Debug.LogWarning("MountainManager: Car not found, disabling.");
            enabled = false;
            return;
        }

        int carSection = Mathf.FloorToInt((car.position.z + totalZOffset) / sectionLength);
        int firstIndex = carSection - sectionsBehind;
        int poolSize = sectionsBehind + sectionsAhead + 1;

        for (int i = 0; i < poolSize; i++)
        {
            int worldIdx = firstIndex + i;
            leftSections.Add(CreateSection(worldIdx, true));
            rightSections.Add(CreateSection(worldIdx, false));
        }
    }

    void Update()
    {
        if (car == null || leftSections.Count == 0) return;

        int carSection = Mathf.FloorToInt((car.position.z + totalZOffset) / sectionLength);
        int neededFirst = carSection - sectionsBehind;

        // Recycle rear sections to front as car moves forward
        while (leftSections[0].worldIndex < neededFirst)
        {
            RecycleRearToFront(leftSections, true);
            RecycleRearToFront(rightSections, false);
        }
    }

    void HandleRecenter(float offset)
    {
        totalZOffset += offset;
        Vector3 shift = new Vector3(0, 0, offset);

        for (int i = 0; i < leftSections.Count; i++)
            leftSections[i].go.transform.position -= shift;
        for (int i = 0; i < rightSections.Count; i++)
            rightSections[i].go.transform.position -= shift;
    }

    SectionData CreateSection(int worldIndex, bool isLeft)
    {
        var go = new GameObject(isLeft ? $"MountainL_{worldIndex}" : $"MountainR_{worldIndex}");
        go.transform.parent = transform;

        var filter = go.AddComponent<MeshFilter>();
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = mountainMaterial;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        float sceneZ = worldIndex * sectionLength - totalZOffset;
        go.transform.position = new Vector3(
            isLeft ? -roadHalfWidth : roadHalfWidth,
            0f,
            sceneZ
        );
        // Mirror left side by flipping X scale
        go.transform.localScale = new Vector3(isLeft ? -1f : 1f, 1f, 1f);

        float noiseSeed = isLeft ? NoiseSeedLeft : NoiseSeedRight;
        float worldZStart = worldIndex * sectionLength;

        Mesh mesh = MountainMeshGenerator.Generate(
            resolutionX, resolutionZ, mountainWidth, sectionLength,
            heightMax, noiseScale, noiseSeed, worldZStart
        );
        filter.sharedMesh = mesh;

        return new SectionData { go = go, mesh = mesh, worldIndex = worldIndex };
    }

    void RecycleRearToFront(List<SectionData> sections, bool isLeft)
    {
        SectionData rear = sections[0];
        sections.RemoveAt(0);

        int newWorldIndex = sections[sections.Count - 1].worldIndex + 1;

        float sceneZ = newWorldIndex * sectionLength - totalZOffset;
        rear.go.transform.position = new Vector3(
            isLeft ? -roadHalfWidth : roadHalfWidth,
            0f,
            sceneZ
        );
        rear.go.name = isLeft ? $"MountainL_{newWorldIndex}" : $"MountainR_{newWorldIndex}";

        float noiseSeed = isLeft ? NoiseSeedLeft : NoiseSeedRight;
        float worldZStart = newWorldIndex * sectionLength;

        MountainMeshGenerator.Generate(
            resolutionX, resolutionZ, mountainWidth, sectionLength,
            heightMax, noiseScale, noiseSeed, worldZStart, rear.mesh
        );

        rear.worldIndex = newWorldIndex;
        sections.Add(rear);
    }

    void OnDestroy()
    {
        foreach (var s in leftSections)
            if (s.mesh != null) Destroy(s.mesh);
        foreach (var s in rightSections)
            if (s.mesh != null) Destroy(s.mesh);
    }
}
