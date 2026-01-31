using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Compensates grid material _ZOffset when world origin recentering occurs.
/// The car physically moves at 50 m/s so the grid scrolls naturally via world-space
/// coordinates. This script only adjusts _ZOffset on recenter events to keep the
/// grid pattern seamless after the car/camera snap back to the origin.
/// Auto-discovers grid materials from this object and RoadSideLeft/RoadSideRight.
/// </summary>
public class GroundScroller : MonoBehaviour
{
    private float totalOffset = 0f;
    private static readonly int ZOffsetID = Shader.PropertyToID("_ZOffset");
    private List<Material> gridMaterials = new List<Material>();

    void Awake()
    {
        // Collect grid material from this object (road)
        var myRenderer = GetComponent<Renderer>();
        if (myRenderer != null && myRenderer.sharedMaterial != null)
            gridMaterials.Add(myRenderer.sharedMaterial);

        // Collect grid materials from road side objects
        foreach (var sideName in new[] { "RoadSideLeft", "RoadSideRight" })
        {
            var obj = GameObject.Find(sideName);
            if (obj != null)
            {
                var r = obj.GetComponent<Renderer>();
                if (r != null && r.sharedMaterial != null && !gridMaterials.Contains(r.sharedMaterial))
                    gridMaterials.Add(r.sharedMaterial);
            }
        }

        // Collect dashed line materials from RoadLines children (they use _ZOffset)
        var roadLines = GameObject.Find("RoadLines");
        if (roadLines != null)
        {
            foreach (Transform child in roadLines.transform)
            {
                var r = child.GetComponent<Renderer>();
                if (r != null && r.sharedMaterial != null
                    && r.sharedMaterial.HasProperty(ZOffsetID)
                    && !gridMaterials.Contains(r.sharedMaterial))
                {
                    gridMaterials.Add(r.sharedMaterial);
                }
            }
        }
    }

    void OnEnable()
    {
        CarMovement.OnRecenter += HandleRecenter;
    }

    void OnDisable()
    {
        CarMovement.OnRecenter -= HandleRecenter;
    }

    void HandleRecenter(float offset)
    {
        totalOffset += offset;
        ApplyOffset();
    }

    void ApplyOffset()
    {
        foreach (var mat in gridMaterials)
        {
            if (mat != null)
                mat.SetFloat(ZOffsetID, totalOffset);
        }
    }

    void OnDestroy()
    {
        ResetOffset();
    }

    void OnApplicationQuit()
    {
        ResetOffset();
    }

    void ResetOffset()
    {
        foreach (var mat in gridMaterials)
        {
            if (mat != null)
                mat.SetFloat(ZOffsetID, 0f);
        }
    }
}
