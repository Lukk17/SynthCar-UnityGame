using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 2, -5);
    [SerializeField] private float lookDownAngle = 4f;

    void LateUpdate()
    {
        if (target == null) return;

        // Follow car with offset (5m behind, 2m above)
        transform.position = target.position + offset;

        // Look slightly down so car appears in the lower third of the frame
        // With FOV 60, offset Y=2, car center ~Y=0.75:
        // angle to car = atan(1.25/5) = 14 degrees below horizontal
        // For car at lower 1/3: camera pitch = 14 - 10 = 4 degrees down
        transform.rotation = Quaternion.Euler(lookDownAngle, 0, 0);
    }
}
