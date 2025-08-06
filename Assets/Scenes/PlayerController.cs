using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 15f;
    private Rigidbody rb;

    // 地面边界限制
    private float xMin = -25f;
    private float xMax = 25f;
    private float zMin = -20f;
    private float zMax = 20f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontalInput, 0f, verticalInput) * moveSpeed * Time.fixedDeltaTime;

        // 计算新位置并限制在边界内
        Vector3 newPosition = rb.position + movement;
        newPosition.x = Mathf.Clamp(newPosition.x, xMin, xMax);
        newPosition.z = Mathf.Clamp(newPosition.z, zMin, zMax);

        rb.MovePosition(newPosition);
    }
}