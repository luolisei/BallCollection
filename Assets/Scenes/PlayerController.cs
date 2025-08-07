/*using UnityEngine;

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
}*/
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float rotationSpeed = 5f; // 控制旋转速度

    private Rigidbody rb;
    private Vector3 movement;

    // 地面边界限制
    private float xMin = -25f;
    private float xMax = 25f;
    private float zMin = -20f;
    private float zMax = 20f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // 防止物理系统干扰旋转
    }

    void Update()
    {
        // 获取输入
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // 创建移动向量
        movement = new Vector3(horizontalInput, 0f, verticalInput).normalized;
    }

    void FixedUpdate()
    {
        // 移动角色
        Vector3 newPosition = rb.position + movement * moveSpeed * Time.fixedDeltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, xMin, xMax);
        newPosition.z = Mathf.Clamp(newPosition.z, zMin, zMax);
        rb.MovePosition(newPosition);

        // 只有当有输入时才旋转
        if (movement != Vector3.zero)
        {
            // 计算目标旋转角度
            Quaternion targetRotation = Quaternion.LookRotation(movement, Vector3.up);

            // 平滑旋转到目标方向
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
    }
}