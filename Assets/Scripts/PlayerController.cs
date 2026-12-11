using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 10f;
    public float laneSpeed = 15f;
    public float jumpForce = 8f;
    public float gravity = 20f;
    public int currentLane = 1;
    public float[] lanePositions = { -2f, 0f, 2f };

    private CharacterController controller;
    private Vector3 moveDirection;
    private bool isSliding = false;
    private float slideTimer = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (GameManager.Instance.IsGameOver) return;

        moveDirection.z = forwardSpeed;

        // لوحة مفاتيح (للتطوير على الكمبيوتر)
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            currentLane = Mathf.Max(0, currentLane - 1);
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            currentLane = Mathf.Min(2, currentLane + 1);
        if (controller.isGrounded && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)))
            moveDirection.y = jumpForce;
        if (controller.isGrounded && Input.GetKeyDown(KeyCode.S))
        {
            isSliding = true;
            slideTimer = 1f;
            controller.height = 1f;
            controller.center = new Vector3(0, 0.5f, 0);
        }

        // لمس الشاشة (للأندرويد)
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.position.x < Screen.width / 2f)
                currentLane = Mathf.Max(0, currentLane - 1);
            else
                currentLane = Mathf.Min(2, currentLane + 1);

            if (touch.position.y > Screen.height / 2f && controller.isGrounded)
                moveDirection.y = jumpForce;
            else if (controller.isGrounded)
            {
                isSliding = true;
                slideTimer = 1f;
                controller.height = 1f;
                controller.center = new Vector3(0, 0.5f, 0);
            }
        }

        if (isSliding)
        {
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0)
            {
                isSliding = false;
                controller.height = 2f;
                controller.center = new Vector3(0, 1f, 0);
            }
        }

        moveDirection.y -= gravity * Time.deltaTime;

        float targetX = lanePositions[currentLane];
        float newX = Mathf.MoveTowards(transform.position.x, targetX, laneSpeed * Time.deltaTime);
        moveDirection.x = (newX - transform.position.x) / Time.deltaTime;

        controller.Move(moveDirection * Time.deltaTime);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Obstacle") && !isSliding)
            GameManager.Instance.GameOver();
    }
}