using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private string targetName = "SynthwaveCar";
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -10);
    [SerializeField] private float lookDownAngle = 5f;

    void Awake()
    {
        // Auto-find target if not assigned
        if (target == null && !string.IsNullOrEmpty(targetName))
        {
            GameObject targetObj = GameObject.Find(targetName);
            if (targetObj != null)
                target = targetObj.transform;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Top-down view: 15m above car, 5m behind to see whole car and road ahead
        // Direct position assignment - no lag at high speeds
        transform.position = target.position + offset;

        // Look down at 45 degrees to see road ahead
        transform.rotation = Quaternion.Euler(lookDownAngle, 0, 0);
    }
}
