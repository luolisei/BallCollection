using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f; // 增加移动速度
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // 防止角色倒下
    }

    void FixedUpdate() // 使用FixedUpdate处理物理移动
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontalInput, 0f, verticalInput) * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }
}
