using UnityEngine;

public class Player : MonoBehaviour
{

    public float moveSpeed = 5f;
    public float jumpForce = 5f;


    public float gravity = -9.81f;

    public CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    public Transform LaunchPort;
    public GameObject bulletT;
    public float BulletSpeed = 10f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        isGrounded = controller.isGrounded;

        // 重置垂直速度如果在地面且不向上移动
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // 小的负值让isGrounded稳定
        }


        // 获取水平输入
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // 计算移动方向（基于自身朝向）
        Vector3 move = Vector3.right * horizontal + Vector3.forward * vertical;
        controller.Move(move * moveSpeed * Time.deltaTime);
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
        {
            controller.transform.rotation = Quaternion.LookRotation(move, Vector3.up);
        }

        // 跳跃检测
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity); // 基于重力的跳跃
        }

        // 应用重力
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
        if (Input.GetMouseButtonDown(0))
        {
            GameObject bullet = Instantiate<GameObject>(bulletT);
            bullet.transform.position = LaunchPort.position;
            bullet.transform.rotation = LaunchPort.rotation;
            Rigidbody bulletRigidbody = bullet.GetComponent<Rigidbody>();
            bulletRigidbody.AddForce(LaunchPort.forward * BulletSpeed);
        }

    }
}
