using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SynthwaveSceneSetup
{
    [MenuItem("Synthwave/Setup Background Scene")]
    public static void SetupBackgroundScene()
    {
        EnsureFolderExists("Assets/Materials");
        EnsureFolderExists("Assets/Materials/Synthwave");

        Material gridMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SynthwaveGrid.mat", "Synthwave/Grid", mat =>
        {
            mat.SetColor("_GridColor", new Color(128f / 255f, 0, 128f / 255f, 1));
            mat.SetColor("_BackgroundColor", new Color(0.02f, 0, 0.02f, 1));
            mat.SetFloat("_GridSize", 10f);
            mat.SetFloat("_LineWidth", 0.5f);
            mat.SetFloat("_ZOffset", 0f);
            mat.SetFloat("_EmissionIntensity", 3f);
        });

        Material skyboxMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SynthwaveSkybox.mat", "Synthwave/Skybox", mat =>
        {
            mat.SetColor("_BottomColor", new Color(128f / 255f, 0, 128f / 255f, 1));
            mat.SetColor("_MidColor", new Color(64f / 255f, 0, 64f / 255f, 1));
            mat.SetColor("_TopColor", new Color(0, 0, 0, 1));
            mat.SetFloat("_MidPoint", 0.3f);
            mat.SetFloat("_HorizonGlow", 1.5f);
            mat.SetFloat("_HorizonGlowWidth", 0.05f);
        });

        Material sunMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SynthwaveSun.mat", "Synthwave/Sun", mat =>
        {
            mat.SetColor("_BottomColor", new Color(128f / 255f, 0, 128f / 255f, 1));
            mat.SetColor("_TopColor", new Color(1f, 165f / 255f, 0, 1));
            mat.SetColor("_StripeColor1", new Color(1f, 0, 1f, 1));
            mat.SetColor("_StripeColor2", new Color(128f / 255f, 0, 128f / 255f, 1));
            mat.SetFloat("_StripeWidth", 0.033f);
            mat.SetFloat("_EmissionIntensity", 2f);
        });

        Material horizonMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SynthwaveHorizon.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(64f / 255f, 0, 64f / 255f, 1));
            mat.SetFloat("_EmissionIntensity", 2f);
        });

        RenderSettings.skybox = skyboxMat;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Color.black;
        RenderSettings.fog = false;

        RemoveDefaultLight();

        CreateGround(gridMat);
        CreateHorizonLine(horizonMat);
        CreateSun(sunMat);
        CreateStarParticles();
        SetupPostProcessing();
        SetupCamera();

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("Synthwave Background Scene setup complete!");
    }

    [MenuItem("Synthwave/Setup Car")]
    public static void SetupCar()
    {
        EnsureFolderExists("Assets/Materials");
        EnsureFolderExists("Assets/Materials/Synthwave");

        // Create car materials
        Material carMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SynthwaveCar.mat", "Synthwave/Car", mat =>
        {
            mat.SetColor("_BaseColor", new Color(0.02f, 0.02f, 0.03f, 1));
            mat.SetColor("_RimColor", new Color(1f, 0.1f, 0.1f, 1));
            mat.SetFloat("_RimPower", 3f);
            mat.SetFloat("_EmissionIntensity", 2f);
        });

        Material taillightMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SynthwaveTaillight.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(1f, 0.05f, 0.05f, 1));
            mat.SetFloat("_EmissionIntensity", 4f);
        });

        // Build car
        GameObject car = BuildCar(carMat, taillightMat);

        // Update camera to follow car
        SetupCameraFollow(car.transform);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("Synthwave Car setup complete!");
    }

    // =============================================
    // CAR BUILDING
    // =============================================

    static GameObject BuildCar(Material carMat, Material taillightMat)
    {
        DestroyExisting("SynthwaveCar");

        GameObject car = new GameObject("SynthwaveCar");
        car.transform.position = new Vector3(0, 0, 0);

        // --- Main body ---
        AddCarPart(car, "Body", PrimitiveType.Cube,
            new Vector3(0, 0.525f, 0), Vector3.zero, new Vector3(1.9f, 0.45f, 4.2f), carMat);

        // --- Hood (front top panel) ---
        AddCarPart(car, "Hood", PrimitiveType.Cube,
            new Vector3(0, 0.77f, 0.95f), Vector3.zero, new Vector3(1.8f, 0.08f, 1.5f), carMat);

        // --- Trunk (rear top panel) ---
        AddCarPart(car, "Trunk", PrimitiveType.Cube,
            new Vector3(0, 0.72f, -1.35f), Vector3.zero, new Vector3(1.8f, 0.08f, 0.9f), carMat);

        // --- Cabin side panels (door panels) ---
        AddCarPart(car, "SideLeft", PrimitiveType.Cube,
            new Vector3(-0.94f, 0.88f, -0.15f), Vector3.zero, new Vector3(0.06f, 0.33f, 1.3f), carMat);
        AddCarPart(car, "SideRight", PrimitiveType.Cube,
            new Vector3(0.94f, 0.88f, -0.15f), Vector3.zero, new Vector3(0.06f, 0.33f, 1.3f), carMat);

        // --- Windshield (angled) ---
        AddCarPart(car, "Windshield", PrimitiveType.Cube,
            new Vector3(0, 1.05f, 0.5f), new Vector3(-20, 0, 0), new Vector3(1.65f, 0.55f, 0.04f), carMat);

        // --- Rear panel (behind cabin) ---
        AddCarPart(car, "RearPanel", PrimitiveType.Cube,
            new Vector3(0, 0.82f, -0.75f), Vector3.zero, new Vector3(1.65f, 0.2f, 0.04f), carMat);

        // --- Bumpers ---
        AddCarPart(car, "FrontBumper", PrimitiveType.Cube,
            new Vector3(0, 0.38f, 2.15f), Vector3.zero, new Vector3(2.0f, 0.18f, 0.12f), carMat);
        AddCarPart(car, "RearBumper", PrimitiveType.Cube,
            new Vector3(0, 0.38f, -2.15f), Vector3.zero, new Vector3(2.0f, 0.18f, 0.12f), carMat);

        // --- Fenders ---
        AddCarPart(car, "FenderFL", PrimitiveType.Cube,
            new Vector3(-0.95f, 0.55f, 1.3f), Vector3.zero, new Vector3(0.1f, 0.22f, 0.65f), carMat);
        AddCarPart(car, "FenderFR", PrimitiveType.Cube,
            new Vector3(0.95f, 0.55f, 1.3f), Vector3.zero, new Vector3(0.1f, 0.22f, 0.65f), carMat);
        AddCarPart(car, "FenderRL", PrimitiveType.Cube,
            new Vector3(-0.95f, 0.55f, -1.3f), Vector3.zero, new Vector3(0.1f, 0.22f, 0.65f), carMat);
        AddCarPart(car, "FenderRR", PrimitiveType.Cube,
            new Vector3(0.95f, 0.55f, -1.3f), Vector3.zero, new Vector3(0.1f, 0.22f, 0.65f), carMat);

        // --- Wheels (Cylinders rotated 90 on Z) ---
        // Unity Cylinder: 2 units tall (Y), 1 unit diameter (XZ)
        // For 0.6m diameter, 0.2m width: scale (0.6, 0.1, 0.6), rot Z=90
        AddCarPart(car, "WheelFL", PrimitiveType.Cylinder,
            new Vector3(-0.9f, 0.3f, 1.3f), new Vector3(0, 0, 90), new Vector3(0.6f, 0.1f, 0.6f), carMat);
        AddCarPart(car, "WheelFR", PrimitiveType.Cylinder,
            new Vector3(0.9f, 0.3f, 1.3f), new Vector3(0, 0, 90), new Vector3(0.6f, 0.1f, 0.6f), carMat);
        AddCarPart(car, "WheelRL", PrimitiveType.Cylinder,
            new Vector3(-0.9f, 0.3f, -1.3f), new Vector3(0, 0, 90), new Vector3(0.6f, 0.1f, 0.6f), carMat);
        AddCarPart(car, "WheelRR", PrimitiveType.Cylinder,
            new Vector3(0.9f, 0.3f, -1.3f), new Vector3(0, 0, 90), new Vector3(0.6f, 0.1f, 0.6f), carMat);

        // --- Taillights (red neon glow) ---
        AddCarPart(car, "TaillightL", PrimitiveType.Cube,
            new Vector3(-0.6f, 0.72f, -2.16f), Vector3.zero, new Vector3(0.3f, 0.08f, 0.04f), taillightMat);
        AddCarPart(car, "TaillightR", PrimitiveType.Cube,
            new Vector3(0.6f, 0.72f, -2.16f), Vector3.zero, new Vector3(0.3f, 0.08f, 0.04f), taillightMat);
        AddCarPart(car, "TaillightCenter", PrimitiveType.Cube,
            new Vector3(0, 0.68f, -2.16f), Vector3.zero, new Vector3(1.0f, 0.03f, 0.04f), taillightMat);

        // --- Headlights (subtle white/yellow) ---
        Material headlightMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SynthwaveHeadlight.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(1f, 0.9f, 0.7f, 1));
            mat.SetFloat("_EmissionIntensity", 3f);
        });
        AddCarPart(car, "HeadlightL", PrimitiveType.Cube,
            new Vector3(-0.65f, 0.6f, 2.16f), Vector3.zero, new Vector3(0.25f, 0.1f, 0.04f), headlightMat);
        AddCarPart(car, "HeadlightR", PrimitiveType.Cube,
            new Vector3(0.65f, 0.6f, 2.16f), Vector3.zero, new Vector3(0.25f, 0.1f, 0.04f), headlightMat);

        // Add movement script
        var movement = car.AddComponent<CarMovement>();
        var so = new SerializedObject(movement);
        so.FindProperty("speed").floatValue = 50f;
        so.FindProperty("recenterThreshold").floatValue = 500f;
        so.FindProperty("gridSize").floatValue = 10f;
        so.ApplyModifiedProperties();

        return car;
    }

    static GameObject AddCarPart(GameObject parent, string name, PrimitiveType type,
        Vector3 localPos, Vector3 localEuler, Vector3 localScale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.parent = parent.transform;
        part.transform.localPosition = localPos;
        part.transform.localEulerAngles = localEuler;
        part.transform.localScale = localScale;

        var renderer = part.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = mat;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        // Remove collider
        var col = part.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);

        return part;
    }

    static void SetupCameraFollow(Transform carTransform)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
            camObj.AddComponent<UniversalAdditionalCameraData>();
        }

        cam.fieldOfView = 60;
        cam.farClipPlane = 70000f;
        cam.nearClipPlane = 0.3f;
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.backgroundColor = Color.black;

        // Ensure URP camera data
        var camData = cam.GetComponent<UniversalAdditionalCameraData>();
        if (camData == null)
            camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
        camData.renderPostProcessing = true;

        // Add or update CameraFollow component
        var follow = cam.GetComponent<CameraFollow>();
        if (follow == null)
            follow = cam.gameObject.AddComponent<CameraFollow>();

        var so = new SerializedObject(follow);
        so.FindProperty("target").objectReferenceValue = carTransform;
        so.FindProperty("offset").vector3Value = new Vector3(0, 2, -5);
        so.FindProperty("lookDownAngle").floatValue = 4f;
        so.ApplyModifiedProperties();

        // Set initial position to match
        cam.transform.position = carTransform.position + new Vector3(0, 2, -5);
        cam.transform.rotation = Quaternion.Euler(4, 0, 0);
    }

    // =============================================
    // BACKGROUND ELEMENTS
    // =============================================

    static void EnsureFolderExists(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        string folder = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent))
            EnsureFolderExists(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }

    static Material CreateOrUpdateMaterial(string assetPath, string shaderName, System.Action<Material> configure)
    {
        Shader shader = Shader.Find(shaderName);
        if (shader == null)
        {
            Debug.LogError($"Shader '{shaderName}' not found! Make sure shaders are compiled.");
            return null;
        }

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        if (mat == null)
        {
            mat = new Material(shader);
            configure(mat);
            AssetDatabase.CreateAsset(mat, assetPath);
        }
        else
        {
            mat.shader = shader;
            configure(mat);
            EditorUtility.SetDirty(mat);
        }
        return mat;
    }

    static void RemoveDefaultLight()
    {
        var light = GameObject.Find("Directional Light");
        if (light != null) Object.DestroyImmediate(light);
    }

    static void CreateGround(Material gridMat)
    {
        DestroyExisting("SynthwaveGround");

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "SynthwaveGround";
        ground.transform.position = new Vector3(0, 0, 25000);
        ground.transform.localScale = new Vector3(1.2f, 1, 7000f);

        var renderer = ground.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = gridMat;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        var collider = ground.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);

        // GroundScroller handles _ZOffset compensation on world origin recenter events.
        // The car physically moves at 50 m/s so the grid scrolls naturally; this script
        // keeps the grid seamless when the car snaps back to the origin.
        ground.AddComponent<GroundScroller>();
    }

    static void CreateHorizonLine(Material horizonMat)
    {
        DestroyExisting("HorizonLine");

        GameObject horizon = GameObject.CreatePrimitive(PrimitiveType.Quad);
        horizon.name = "HorizonLine";
        horizon.transform.position = new Vector3(0, 0.5f, 60000);
        horizon.transform.localScale = new Vector3(2000, 1, 1);
        horizon.transform.rotation = Quaternion.Euler(0, 180, 0);

        var renderer = horizon.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = horizonMat;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        var collider = horizon.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }

    static void CreateSun(Material sunMat)
    {
        DestroyExisting("SynthwaveSun");

        GameObject sun = GameObject.CreatePrimitive(PrimitiveType.Quad);
        sun.name = "SynthwaveSun";
        sun.transform.position = new Vector3(0, 4750, 45000);
        sun.transform.localScale = new Vector3(9500, 9500, 1);
        sun.transform.rotation = Quaternion.Euler(0, 180, 0);

        var renderer = sun.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = sunMat;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        var collider = sun.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }

    static void CreateStarParticles()
    {
        DestroyExisting("StarParticles");

        GameObject starsParent = new GameObject("StarParticles");
        starsParent.transform.position = Vector3.zero;

        Material starMat = CreateStarMaterial();

        Random.InitState(42);

        for (int i = 0; i < 200; i++)
        {
            GameObject star = GameObject.CreatePrimitive(PrimitiveType.Quad);
            star.name = $"Star_{i}";
            star.transform.parent = starsParent.transform;

            float x = Random.Range(-20000f, 20000f);
            float y = Random.Range(500f, 8000f);
            float z = Random.Range(-5000f, 55000f);
            star.transform.position = new Vector3(x, y, z);

            float size = Random.Range(10f, 30f);
            star.transform.localScale = new Vector3(size, size, 1);
            star.transform.rotation = Quaternion.Euler(0, 180, 0);

            var renderer = star.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = starMat;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            var col = star.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
        }
    }

    static Material CreateStarMaterial()
    {
        string path = "Assets/Materials/Synthwave/StarMat.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null) AssetDatabase.DeleteAsset(path);

        Shader shader = Shader.Find("Synthwave/UnlitGlow");
        if (shader == null)
        {
            Debug.LogError("Synthwave/UnlitGlow shader not found!");
            return null;
        }

        mat = new Material(shader);
        mat.SetColor("_Color", Color.white);
        mat.SetFloat("_EmissionIntensity", 3f);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static void SetupPostProcessing()
    {
        DestroyExisting("PostProcessVolume");

        GameObject volumeObj = new GameObject("PostProcessVolume");
        Volume volume = volumeObj.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10; // Override the default volume profile

        string profilePath = "Assets/Settings/SynthwavePostProcessProfile.asset";
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);

        // Delete and recreate to ensure clean sub-asset serialization
        if (profile != null)
            AssetDatabase.DeleteAsset(profilePath);

        profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, profilePath);

        // Bloom — moderate glow without haze
        Bloom bloom = ScriptableObject.CreateInstance<Bloom>();
        bloom.active = true;
        bloom.threshold.Override(0.8f);
        bloom.intensity.Override(0.75f);
        bloom.scatter.Override(0.7f);
        bloom.name = "Bloom";
        profile.components.Add(bloom);
        AssetDatabase.AddObjectToAsset(bloom, profile);

        // Vignette — subtle dark edges
        Vignette vignette = ScriptableObject.CreateInstance<Vignette>();
        vignette.active = true;
        vignette.intensity.Override(0.3f);
        vignette.color.Override(new Color(0.1f, 0, 0.2f));
        vignette.name = "Vignette";
        profile.components.Add(vignette);
        AssetDatabase.AddObjectToAsset(vignette, profile);

        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();

        volume.sharedProfile = profile;

        // Ensure built-in fog is disabled
        RenderSettings.fog = false;
    }

    static void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
            camObj.AddComponent<UniversalAdditionalCameraData>();
        }

        cam.transform.position = new Vector3(0, 2, -5);
        cam.transform.rotation = Quaternion.Euler(4, 0, 0);
        cam.fieldOfView = 60;
        cam.farClipPlane = 70000f;
        cam.nearClipPlane = 0.3f;
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.backgroundColor = Color.black;

        var camData = cam.GetComponent<UniversalAdditionalCameraData>();
        if (camData == null)
            camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
        camData.renderPostProcessing = true;
    }

    [MenuItem("Synthwave/Setup Mountains")]
    public static void SetupMountains()
    {
        EnsureFolderExists("Assets/Materials");
        EnsureFolderExists("Assets/Materials/Synthwave");

        Material mountainMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SynthwaveMountain.mat", "Synthwave/Mountain", mat =>
        {
            mat.SetColor("_BaseColor", new Color(0.01f, 0.01f, 0.04f, 1));
            mat.SetColor("_WireColor", new Color(0f, 0.6f, 1f, 1));
            mat.SetFloat("_WireWidth", 1.5f);
            mat.SetFloat("_EmissionIntensity", 2.5f);
        });

        DestroyExisting("SynthwaveMountains");

        GameObject mountainsObj = new GameObject("SynthwaveMountains");

        var manager = mountainsObj.AddComponent<MountainManager>();
        var so = new SerializedObject(manager);
        so.FindProperty("car").objectReferenceValue = FindCarTransform();
        so.FindProperty("mountainMaterial").objectReferenceValue = mountainMat;
        so.FindProperty("sectionLength").floatValue = 200f;
        so.FindProperty("sectionsAhead").intValue = 5;
        so.FindProperty("sectionsBehind").intValue = 1;
        so.FindProperty("roadHalfWidth").floatValue = 30f;
        so.FindProperty("mountainWidth").floatValue = 60f;
        so.FindProperty("heightMax").floatValue = 30f;
        so.FindProperty("noiseScale").floatValue = 0.03f;
        so.FindProperty("resolutionX").intValue = 24;
        so.FindProperty("resolutionZ").intValue = 40;
        so.ApplyModifiedProperties();

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("Synthwave Mountains setup complete!");
    }

    [MenuItem("Synthwave/Setup Road Sides")]
    public static void SetupRoadSides()
    {
        EnsureFolderExists("Assets/Materials");
        EnsureFolderExists("Assets/Materials/Synthwave");

        // Violet grid material for road sides - same shader as road but violet shade
        Material roadSideMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SynthwaveRoadSide.mat", "Synthwave/Grid", mat =>
        {
            mat.SetColor("_GridColor", new Color(0.4f, 0f, 0.6f, 1));
            mat.SetColor("_BackgroundColor", new Color(0.015f, 0f, 0.025f, 1));
            mat.SetFloat("_GridSize", 10f);
            mat.SetFloat("_LineWidth", 0.5f);
            mat.SetFloat("_ZOffset", 0f);
            mat.SetFloat("_EmissionIntensity", 2.5f);
        });

        // Road is 12m wide (scale 1.2 * 10-unit plane), centered at X=0
        // Road sides: 24m each, left centered at X=-18, right centered at X=18
        // Same Z as ground: (0, 0, 25000) with Z scale 7000

        CreateRoadSide("RoadSideLeft", new Vector3(-18f, 0f, 25000f), roadSideMat);
        CreateRoadSide("RoadSideRight", new Vector3(18f, 0f, 25000f), roadSideMat);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("Synthwave Road Sides setup complete!");
    }

    [MenuItem("Synthwave/Setup Road Lines")]
    public static void SetupRoadLines()
    {
        EnsureFolderExists("Assets/Materials");
        EnsureFolderExists("Assets/Materials/Synthwave");

        // Update road to black material (RGB 0,0,0, no wireframe)
        Material blackRoadMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/BlackRoad.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", Color.black);
            mat.SetFloat("_EmissionIntensity", 1f);
        });
        UpdateGroundMaterial(blackRoadMat);

        // Dashed white center line (RGB 255,255,255, 0.5m thick)
        Material dashedWhiteMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/DashedWhiteLine.mat", "Synthwave/DashedLine", mat =>
        {
            mat.SetColor("_Color", Color.white);
            mat.SetFloat("_EmissionIntensity", 4f);
            mat.SetFloat("_DashLength", 5f);
            mat.SetFloat("_GapLength", 5f);
            mat.SetFloat("_ZOffset", 0f);
        });

        // Solid red edge lines (RGB 255,0,0, 0.5m thick)
        Material solidRedMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SolidRedLine.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(1f, 0f, 0f, 1));
            mat.SetFloat("_EmissionIntensity", 4f);
        });

        // Solid white outer lines (RGB 255,255,255, 1m thick)
        Material solidWhiteOuterMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/SolidWhiteOuterLine.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", Color.white);
            mat.SetFloat("_EmissionIntensity", 4f);
        });

        DestroyExisting("RoadLines");
        GameObject roadLines = new GameObject("RoadLines");

        // Center dashed line (X=0, 0.5m thick, scale.x=0.05)
        CreateRoadLine(roadLines, "CenterDashedLine", new Vector3(0f, 0.01f, 25000f),
            new Vector3(0.05f, 1f, 7000f), dashedWhiteMat);

        // Left/right edge lines at X=±6m (solid red, 0.5m thick, scale.x=0.05)
        CreateRoadLine(roadLines, "LeftEdgeLine", new Vector3(-6f, 0.01f, 25000f),
            new Vector3(0.05f, 1f, 7000f), solidRedMat);
        CreateRoadLine(roadLines, "RightEdgeLine", new Vector3(6f, 0.01f, 25000f),
            new Vector3(0.05f, 1f, 7000f), solidRedMat);

        // Left/right outer lines at X=±12m (solid white, 1m thick, scale.x=0.1)
        CreateRoadLine(roadLines, "LeftOuterLine", new Vector3(-12f, 0.01f, 25000f),
            new Vector3(0.1f, 1f, 7000f), solidWhiteOuterMat);
        CreateRoadLine(roadLines, "RightOuterLine", new Vector3(12f, 0.01f, 25000f),
            new Vector3(0.1f, 1f, 7000f), solidWhiteOuterMat);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("Synthwave Road Lines setup complete!");
    }

    static void CreateRoadLine(GameObject parent, string name, Vector3 position, Vector3 scale, Material mat)
    {
        GameObject line = GameObject.CreatePrimitive(PrimitiveType.Plane);
        line.name = name;
        line.transform.parent = parent.transform;
        line.transform.position = position;
        line.transform.localScale = scale;

        var renderer = line.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = mat;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        var collider = line.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }

    static void UpdateGroundMaterial(Material mat)
    {
        var ground = GameObject.Find("SynthwaveGround");
        if (ground != null)
        {
            var renderer = ground.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = mat;
            }
        }
    }

    static void CreateRoadSide(string name, Vector3 position, Material mat)
    {
        DestroyExisting(name);

        GameObject side = GameObject.CreatePrimitive(PrimitiveType.Plane);
        side.name = name;
        side.transform.position = position;
        // 24m wide (2.4 * 10-unit plane), same length as road (7000 * 10-unit plane)
        side.transform.localScale = new Vector3(2.4f, 1f, 7000f);

        var renderer = side.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = mat;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        var collider = side.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }

    // =============================================
    // CITY SKYLINE
    // =============================================

    [MenuItem("Synthwave/Setup City")]
    public static void SetupCity()
    {
        EnsureFolderExists("Assets/Materials");
        EnsureFolderExists("Assets/Materials/Synthwave");

        // Create neon glow materials for city zones
        Material violetGlow = CreateOrUpdateMaterial("Assets/Materials/Synthwave/CityViolet.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(1f, 0.78f, 0.2f, 1)); // Gold
            mat.SetFloat("_EmissionIntensity", 3f);
        });
        Material redGlow = CreateOrUpdateMaterial("Assets/Materials/Synthwave/CityRed.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(1f, 1f, 1f, 1)); // White
            mat.SetFloat("_EmissionIntensity", 3f);
        });
        Material blueGlow = CreateOrUpdateMaterial("Assets/Materials/Synthwave/CityBlue.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(1f, 1f, 1f, 1)); // White
            mat.SetFloat("_EmissionIntensity", 3f);
        });
        Material bridgeGlow = CreateOrUpdateMaterial("Assets/Materials/Synthwave/CityBridge.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(0.3f, 0f, 0.5f, 1));
            mat.SetFloat("_EmissionIntensity", 2.5f);
        });
        Material balloonRedGlow = CreateOrUpdateMaterial("Assets/Materials/Synthwave/BalloonRed.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(1f, 0.15f, 0.3f, 1));
            mat.SetFloat("_EmissionIntensity", 3f);
        });
        Material balloonBlueGlow = CreateOrUpdateMaterial("Assets/Materials/Synthwave/BalloonBlue.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(0.2f, 0.4f, 1f, 1));
            mat.SetFloat("_EmissionIntensity", 3f);
        });
        Material basketGlow = CreateOrUpdateMaterial("Assets/Materials/Synthwave/BalloonBasket.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(0.6f, 0.3f, 0.1f, 1));
            mat.SetFloat("_EmissionIntensity", 2f);
        });

        DestroyExisting("SynthwaveCity");
        GameObject city = new GameObject("SynthwaveCity");
        city.transform.position = new Vector3(0, 0, 30000); // Closer to camera for visibility

        // ---- 5 Skyscrapers ---- (scaled so tallest = ~25% of sun height 9500 = 2375)
        // Each split into 3 color zones: bottom=violet, mid=red, top=blue
        float[][] buildings = new float[][]
        {
            // localX, width, depth, totalHeight
            new float[] { -1600f, 360f, 240f,  800f },
            new float[] {  -640f, 420f, 300f, 1280f },
            new float[] {   240f, 480f, 300f, 2400f },  // tallest ≈ 25% of 9500
            new float[] {  1200f, 390f, 270f, 1600f },
            new float[] {  2240f, 300f, 210f,  960f },
        };

        for (int i = 0; i < buildings.Length; i++)
        {
            float bx = buildings[i][0];
            float bw = buildings[i][1];
            float bd = buildings[i][2];
            float bh = buildings[i][3];

            float sectionH = bh / 3f;

            // Bottom third - violet
            AddCityPart(city, $"Building{i + 1}_Base", PrimitiveType.Cube,
                new Vector3(bx, sectionH * 0.5f, 0),
                Vector3.zero,
                new Vector3(bw, sectionH, bd),
                violetGlow);

            // Middle third - red
            AddCityPart(city, $"Building{i + 1}_Mid", PrimitiveType.Cube,
                new Vector3(bx, sectionH * 1.5f, 0),
                Vector3.zero,
                new Vector3(bw, sectionH, bd),
                redGlow);

            // Top third - blue
            AddCityPart(city, $"Building{i + 1}_Top", PrimitiveType.Cube,
                new Vector3(bx, sectionH * 2.5f, 0),
                Vector3.zero,
                new Vector3(bw, sectionH, bd),
                blueGlow);

            // Antenna/spire on top
            AddCityPart(city, $"Building{i + 1}_Antenna", PrimitiveType.Cube,
                new Vector3(bx, bh + 80f, 0),
                Vector3.zero,
                new Vector3(32f, 160f, 32f),
                blueGlow);
        }

        // ---- Arched Bridge (connecting Building 2 at X=-640 and Building 3 at X=240) ----
        float archStartX = -640f;
        float archEndX = 240f;
        float archMidX = (archStartX + archEndX) * 0.5f;
        float archSpan = archEndX - archStartX;
        float archY = 640f;

        // Bridge deck
        AddCityPart(city, "ArchBridge_Deck", PrimitiveType.Cube,
            new Vector3(archMidX, archY, 0),
            Vector3.zero,
            new Vector3(archSpan, 48f, 320f),
            bridgeGlow);

        // Arch segments (approximate arch with angled pieces above the deck)
        int archSegments = 7;
        for (int i = 0; i < archSegments; i++)
        {
            float t = (float)i / (archSegments - 1);
            float ax = Mathf.Lerp(archStartX, archEndX, t);
            float archHeight = Mathf.Sin(t * Mathf.PI) * 400f; // arch rises 400m above deck
            float ay = archY + 24f + archHeight;

            AddCityPart(city, $"ArchBridge_Seg{i}", PrimitiveType.Cube,
                new Vector3(ax, ay, 0),
                Vector3.zero,
                new Vector3(64f, 64f, 240f),
                violetGlow);
        }

        // Arch support pillars at each end
        AddCityPart(city, "ArchBridge_PillarL", PrimitiveType.Cube,
            new Vector3(archStartX, archY * 0.5f, 0),
            Vector3.zero,
            new Vector3(128f, archY, 192f),
            bridgeGlow);
        AddCityPart(city, "ArchBridge_PillarR", PrimitiveType.Cube,
            new Vector3(archEndX, archY * 0.5f, 0),
            Vector3.zero,
            new Vector3(128f, archY, 192f),
            bridgeGlow);

        // ---- Highway Elevated Bridge (3200m long across front at Y=480) ----
        float hwY = 480f;
        float hwLength = 3200f;
        float hwStartX = -1600f;
        float hwMidX = hwStartX + hwLength * 0.5f;

        // Main deck
        AddCityPart(city, "Highway_Deck", PrimitiveType.Cube,
            new Vector3(hwMidX, hwY, 480f),
            Vector3.zero,
            new Vector3(hwLength, 32f, 288f),
            bridgeGlow);

        // Railings
        AddCityPart(city, "Highway_RailF", PrimitiveType.Cube,
            new Vector3(hwMidX, hwY + 40f, 624f),
            Vector3.zero,
            new Vector3(hwLength, 48f, 16f),
            redGlow);
        AddCityPart(city, "Highway_RailB", PrimitiveType.Cube,
            new Vector3(hwMidX, hwY + 40f, 336f),
            Vector3.zero,
            new Vector3(hwLength, 48f, 16f),
            redGlow);

        // Support pillars every 800m
        for (int i = 0; i <= 4; i++)
        {
            float px = hwStartX + i * 800f;
            AddCityPart(city, $"Highway_Pillar{i}", PrimitiveType.Cube,
                new Vector3(px, hwY * 0.5f, 480f),
                Vector3.zero,
                new Vector3(96f, hwY, 128f),
                violetGlow);
        }

        // ---- 3 Hot Air Balloons ----
        CreateBalloon(city, "Balloon1", new Vector3(-2400f, 3520f, 0), 400f, violetGlow, basketGlow);
        CreateBalloon(city, "Balloon2", new Vector3(1280f, 3840f, -320f), 352f, balloonRedGlow, basketGlow);
        CreateBalloon(city, "Balloon3", new Vector3(4000f, 3360f, 160f), 320f, balloonBlueGlow, basketGlow);

        // ---- City Bottom Fog ---- (subtle violet haze at building bases only)
        CreateCityBottomFog(city);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("Synthwave City setup complete!");
    }

    static void CreateBalloon(GameObject parent, string name, Vector3 localPos,
        float envelopeSize, Material envelopeMat, Material basketMat)
    {
        // Balloon envelope (sphere)
        AddCityPart(parent, name + "_Envelope", PrimitiveType.Sphere,
            localPos,
            Vector3.zero,
            new Vector3(envelopeSize, envelopeSize * 1.2f, envelopeSize),
            envelopeMat);

        // Basket (small cube below)
        float basketY = localPos.y - envelopeSize * 0.8f;
        AddCityPart(parent, name + "_Basket", PrimitiveType.Cube,
            new Vector3(localPos.x, basketY, localPos.z),
            Vector3.zero,
            new Vector3(envelopeSize * 0.35f, envelopeSize * 0.25f, envelopeSize * 0.35f),
            basketMat);

        // Ropes (4 thin cubes connecting basket to envelope)
        float ropeLen = envelopeSize * 0.55f;
        float ropeY = basketY + ropeLen * 0.5f + envelopeSize * 0.1f;
        float ropeOffset = envelopeSize * 0.15f;
        float ropeAngle = Mathf.Atan2(ropeOffset, ropeLen) * Mathf.Rad2Deg;

        AddCityPart(parent, name + "_RopeFL", PrimitiveType.Cube,
            new Vector3(localPos.x - ropeOffset, ropeY, localPos.z - ropeOffset),
            new Vector3(0, 0, ropeAngle),
            new Vector3(0.5f, ropeLen, 0.5f),
            basketMat);
        AddCityPart(parent, name + "_RopeFR", PrimitiveType.Cube,
            new Vector3(localPos.x + ropeOffset, ropeY, localPos.z - ropeOffset),
            new Vector3(0, 0, -ropeAngle),
            new Vector3(0.5f, ropeLen, 0.5f),
            basketMat);
        AddCityPart(parent, name + "_RopeBL", PrimitiveType.Cube,
            new Vector3(localPos.x - ropeOffset, ropeY, localPos.z + ropeOffset),
            new Vector3(ropeAngle, 0, 0),
            new Vector3(0.5f, ropeLen, 0.5f),
            basketMat);
        AddCityPart(parent, name + "_RopeBR", PrimitiveType.Cube,
            new Vector3(localPos.x + ropeOffset, ropeY, localPos.z + ropeOffset),
            new Vector3(-ropeAngle, 0, 0),
            new Vector3(0.5f, ropeLen, 0.5f),
            basketMat);
    }

    static void CreateCityBottomFog(GameObject city)
    {
        Material fogMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/CityFog.mat", "Synthwave/CityFog", mat =>
        {
            // Violet RGB 128,0,128
            mat.SetColor("_FogColor", new Color(128f / 255f, 0f, 128f / 255f, 1f));
            mat.SetFloat("_Density", 0.25f); // low density for subtle effect
        });

        // City spans roughly X=-2400 to X=4400, so ~7000 wide centered at X=800
        // Fog height: 500m from ground level, only at building bases
        // Placed slightly in front of buildings (local Z=300) to be visible from camera
        GameObject fogQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        fogQuad.name = "CityBottomFog";
        fogQuad.transform.parent = city.transform;
        fogQuad.transform.localPosition = new Vector3(800f, 250f, 300f);
        fogQuad.transform.localEulerAngles = new Vector3(0, 180, 0); // face camera
        fogQuad.transform.localScale = new Vector3(8000f, 500f, 1f);

        var renderer = fogQuad.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = fogMat;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        var col = fogQuad.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);
    }

    static GameObject AddCityPart(GameObject parent, string name, PrimitiveType type,
        Vector3 localPos, Vector3 localEuler, Vector3 localScale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.parent = parent.transform;
        part.transform.localPosition = localPos;
        part.transform.localEulerAngles = localEuler;
        part.transform.localScale = localScale;

        var renderer = part.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = mat;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        var col = part.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);

        return part;
    }

    static Transform FindCarTransform()
    {
        var car = GameObject.Find("SynthwaveCar");
        return car != null ? car.transform : null;
    }

    static void DestroyExisting(string name)
    {
        var existing = GameObject.Find(name);
        if (existing != null) Object.DestroyImmediate(existing);
    }

    [MenuItem("Synthwave/Setup Palm Trees")]
    public static void SetupPalmTrees()
    {
        EnsureFolderExists("Assets/Materials");
        EnsureFolderExists("Assets/Materials/Synthwave");

        // Create silhouette material - dark purple/black for synthwave aesthetic
        Material silhouetteMat = CreateOrUpdateMaterial("Assets/Materials/Synthwave/PalmSilhouette.mat", "Synthwave/UnlitGlow", mat =>
        {
            mat.SetColor("_Color", new Color(0.02f, 0.01f, 0.03f, 1f));
            mat.SetFloat("_EmissionIntensity", 1f);
        });

        // Load palm prefabs - only specific variants
        string[] prefabNames = new string[]
        {
            "Coconut_Palm_Tree01",
            "Coconut_Palm_Tree03",
            "Coconut_Palm_Tree08",
            "Coconut_Palm_Tree09",
            "Coconut_Palm_Tree10",
            "Coconut_Palm_Tree11"
        };

        GameObject[] palmPrefabs = new GameObject[prefabNames.Length];
        for (int i = 0; i < prefabNames.Length; i++)
        {
            string path = $"Assets/Coconut Palm Tree Pack/Prefabs/{prefabNames[i]}.prefab";
            palmPrefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (palmPrefabs[i] == null)
            {
                Debug.LogError($"SetupPalmTrees: Could not load prefab at {path}");
                return;
            }
        }

        // Find or create PalmManager GameObject
        GameObject palmManager = GameObject.Find("PalmManager");
        if (palmManager == null)
        {
            palmManager = new GameObject("PalmManager");
        }

        // Add or get PalmManager component
        PalmManager manager = palmManager.GetComponent<PalmManager>();
        if (manager == null)
        {
            manager = palmManager.AddComponent<PalmManager>();
        }

        // Configure via SerializedObject to set private serialized fields
        SerializedObject so = new SerializedObject(manager);
        so.FindProperty("silhouetteMaterial").objectReferenceValue = silhouetteMat;

        SerializedProperty prefabsArray = so.FindProperty("palmPrefabs");
        prefabsArray.arraySize = palmPrefabs.Length;
        for (int i = 0; i < palmPrefabs.Length; i++)
        {
            prefabsArray.GetArrayElementAtIndex(i).objectReferenceValue = palmPrefabs[i];
        }

        // Set positioning
        so.FindProperty("leftRowX").floatValue = -25f;
        so.FindProperty("rightRowX").floatValue = 25f;
        so.FindProperty("treeSpacing").floatValue = 10f;
        so.FindProperty("sectionLength").floatValue = 200f;
        so.FindProperty("sectionsAhead").intValue = 5;
        so.FindProperty("sectionsBehind").intValue = 1;
        so.FindProperty("minHeight").floatValue = 15f;
        so.FindProperty("maxHeight").floatValue = 25f;

        so.ApplyModifiedProperties();

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("Palm Trees setup complete! 6 prefab variants loaded, positioned at X=±25m.");
    }
}
