using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    [SerializeField]private LevelManager levelManager;
    public float moveSpeed = 7f;
    public float jumpForce = 12f;
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);
    public LayerMask groundLayer;

    
    private Rigidbody2D rb;
    private float moveX;
    private bool isGrounded;
    private bool jumpRequested;
    private bool onExitDoor = false;
    private bool onBackDoor = false;
    private Vector3 backdoordestination;
    
    void Awake() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        var kb = Keyboard.current;
        moveX = 0f;
        if (kb != null)
        {
            moveX = 0f;
            if (WindowController.IsKeyDown(VK.D) || WindowController.IsKeyDown(VK.RIGHT)) moveX += 1f;
            if (WindowController.IsKeyDown(VK.A) || WindowController.IsKeyDown(VK.LEFT))  moveX -= 1f;
            if (WindowController.WasKeyPressed(VK.SPACE) && isGrounded) jumpRequested = true;
            if (WindowController.WasKeyPressed(VK.W) || WindowController.WasKeyPressed(VK.UP)) DoorProcess();
        }
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);

        float vy = rb.linearVelocity.y;
        float gravitaldiv;
        if (jumpRequested)
        {
            vy = jumpForce;
            jumpRequested = false;
        }
        if(vy < -0.001)
        {
            gravitaldiv = 1.05f;
        }
        else gravitaldiv = 1f;

        rb.linearVelocity = new Vector2(moveX * moveSpeed, vy*gravitaldiv);
    }

    private void DoorProcess()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, 1, LayerMask.GetMask("Door"));
        if (hit != null)
        {
            if (hit.gameObject.CompareTag("ExitDoor"))
            {
                if (hit.gameObject.GetComponent<Door>().Validation())
                {
                    levelManager.ClearLevel();
                }
            }
            if (hit.gameObject.CompareTag("BackDoor"))
            {
                gameObject.transform.position = hit.gameObject.GetComponent<BackDoor>().GetConnectedDoorPos();
                StartCoroutine(levelManager.VisitBackStage());
            }
        }
    }
}
