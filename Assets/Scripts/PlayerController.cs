using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class PlayerController : MonoBehaviour
{
    public float accel = 5f, frict = 0.99f, jumpHeight = 6f, gravity = 9.81f;
    public float climbSpeed = 4f;   // Speed of wall climbing
    public bool canClimbWalls = false;

    public float health, maxHealth = 100f;
    public Camera mainCam;

    private Vector3 velocity;
    private bool isGrounded;
    private bool canAirJump;
    private BoxCollider col;

    void Start()
    {
        col = GetComponent<BoxCollider>();
        health = maxHealth;
    }

    void Update()
    {
        if (mainCam == null)
        {
            Debug.LogWarning("PlayerController: mainCam not assigned.");
            return;
        }

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(h, 0f, v).normalized;

        if (input.sqrMagnitude > 0.01f)
        {
            Vector3 moveDir = mainCam.transform.TransformDirection(input);
            moveDir.y = 0f;
            moveDir.Normalize();
            velocity.x += moveDir.x * accel * Time.deltaTime;
            velocity.z += moveDir.z * accel * Time.deltaTime;
        }

        velocity.x *= frict;
        velocity.z *= frict;

        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || canAirJump))
        {
            velocity.y = jumpHeight;
            if (canAirJump && !isGrounded)
                canAirJump = false;
            isGrounded = false;
        }

        // Only apply gravity if not climbing
        if (!canClimbWalls || !IsTouchingWall())
            velocity.y -= gravity * Time.deltaTime;

        Move(velocity * Time.deltaTime);
    }

    void Move(Vector3 move)
    {
        isGrounded = false;

        Vector3 newPos = transform.position + move;

        if (CheckCollision(newPos))
        {
            Vector3 horizMove = new(move.x, 0f, move.z);
            Vector3 vertMove = new(0f, move.y, 0f);

            Vector3 horizPos = transform.position + horizMove;
            if (!CheckCollision(horizPos))
            {
                transform.position = horizPos;
            }
            else
            {
                // Wall climbing override
                if (canClimbWalls && Input.GetAxisRaw("Vertical") > 0)
                {
                    transform.position += Vector3.up * climbSpeed * Time.deltaTime;
                    velocity.y = 0f; // cancel gravity fall
                }
                else
                {
                    velocity.x = 0f;
                    velocity.z = 0f;
                }
            }

            Vector3 vertPos = transform.position + vertMove;
            if (!CheckCollision(vertPos))
            {
                transform.position = vertPos;
            }
            else
            {
                if (move.y < 0f) { isGrounded = true; canAirJump = true; }
                velocity.y = 0f;
            }
        }
        else
        {
            transform.position = newPos;
        }
    }

    bool CheckCollision(Vector3 testPos)
    {
        if (col == null) return false;

        Vector3 size = col.size;
        Vector3 center = testPos + col.center;
        Collider[] hits = Physics.OverlapBox(center, size * 0.5f, Quaternion.identity);

        foreach (var hit in hits)
        {
            if (hit != null && hit != col)
            {
                return true;
            }
        }
        return false;
    }

    bool IsTouchingWall()
    {
        // Small forward check for wall detection
        Vector3 dir = transform.forward;
        return Physics.Raycast(transform.position, dir, col.size.z * 0.6f);
    }
}