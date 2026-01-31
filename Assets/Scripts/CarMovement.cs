using UnityEngine;
using UnityEngine.InputSystem;

public class CarMovement : MonoBehaviour
{
    [SerializeField] private float speed = 50f;
    [SerializeField] private float rotationSpeed = 45f; // degrees per second
    [SerializeField] private float recenterThreshold = 500f;
    [SerializeField] private float gridSize = 10f;
    [SerializeField] private string leftLineName = "LeftOuterLine";
    [SerializeField] private string rightLineName = "RightOuterLine";

    private float minX = -12f; // fallback value
    private float maxX = 12f;  // fallback value

    public static event System.Action<float> OnRecenter;

    void Awake()
    {
        // Query white line positions at runtime
        GameObject leftLine = GameObject.Find(leftLineName);
        GameObject rightLine = GameObject.Find(rightLineName);

        if (leftLine != null)
            minX = leftLine.transform.position.x;
        else
            Debug.LogWarning($"CarMovement: Could not find '{leftLineName}', using default minX={minX}");

        if (rightLine != null)
            maxX = rightLine.transform.position.x;
        else
            Debug.LogWarning($"CarMovement: Could not find '{rightLineName}', using default maxX={maxX}");
    }

    void Update()
    {
        // Handle turning input using new Input System
        float turnInput = 0f;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.leftArrowKey.isPressed)
                turnInput = -1f;
            if (keyboard.rightArrowKey.isPressed)
                turnInput = 1f;
        }

        // Rotate car around Y axis (45 degrees per second)
        transform.Rotate(0f, turnInput * rotationSpeed * Time.deltaTime, 0f);

        // Move forward along world Z axis at 50 m/s
        // Plus lateral movement based on car's rotation (drifts in facing direction)
        Vector3 forward = transform.forward;
        float xMovement = forward.x * speed * Time.deltaTime;
        float zMovement = speed * Time.deltaTime;

        transform.position += new Vector3(xMovement, 0f, zMovement);

        // Clamp X position to white line edges (queried at runtime)
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;

        // World origin recentering to avoid floating-point precision issues
        // Shift back by a multiple of gridSize so the world-space grid pattern is seamless
        if (transform.position.z > recenterThreshold)
        {
            float offset = Mathf.Floor(transform.position.z / gridSize) * gridSize;
            transform.position = new Vector3(
                transform.position.x,
                transform.position.y,
                transform.position.z - offset
            );
            OnRecenter?.Invoke(offset);
        }
    }
}
