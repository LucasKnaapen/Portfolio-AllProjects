using UnityEngine;

public class MovementScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float smoothTime = 0.3f;
    public float jumpForce = 7f;
    public LayerMask WhatIsGround;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;

    private Rigidbody rb;
    private Vector3 velocity = Vector3.zero;
    public Camera playerCamera;
    private bool isGrounded;
    private bool isMouseLocked = true;



    void Start()
    {
        rb = GetComponent<Rigidbody>();
        /*playerCamera = Camera.main;*/
        rb.freezeRotation = true;
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 forward = playerCamera.transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = playerCamera.transform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 targetDirection = forward * moveZ + right * moveX;
        Vector3 targetVelocity = targetDirection.normalized * moveSpeed;

        Vector3 currentHorizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 smoothedVelocity = Vector3.SmoothDamp(currentHorizontalVelocity, targetVelocity, ref velocity, smoothTime);

        rb.linearVelocity = new Vector3(smoothedVelocity.x, rb.linearVelocity.y, smoothedVelocity.z);

        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, WhatIsGround);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isMouseLocked = !isMouseLocked; 
            UpdateCursorState();
        }
    }

    void UpdateCursorState()
    {
        Cursor.lockState = isMouseLocked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !isMouseLocked;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

}