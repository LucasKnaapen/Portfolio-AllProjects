using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class SimpleWalk : MonoBehaviour
{
    public float moveSpeed = 5f;        // Bewegsnelheid
    public float maxSpeed = 5f;         // Maximale snelheid
    public float groundDrag = 4f;       // Wrijving op de grond

    private Rigidbody rb;
    private Vector2 moveInput;          // Voor de beweging (2D input)
    private PlayerInput playerInput;    // PlayerInput component voor het nieuwe Input System

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // Voorkomt rotatie door fysica

        // Verkrijg de PlayerInput component
        playerInput = GetComponent<PlayerInput>();
    }

    void Update()
    {
        // Haal de invoer op via de PlayerInput component (nieuw Input System)
        moveInput = playerInput.actions["Move"].ReadValue<Vector2>(); // De "Move" actie in de InputMap
    }

    void FixedUpdate()
    {
        // Voeg kracht toe voor de beweging
        Vector3 moveDir = new Vector3(moveInput.x, 0f, moveInput.y).normalized;

        // Voeg de beweging toe via AddForce
        rb.AddForce(moveDir * moveSpeed, ForceMode.Force);

        // Beperk de snelheid tot maxSpeed
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVel.magnitude > maxSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }

        // Voeg drag toe wanneer de speler niet beweegt
        if (moveInput.magnitude == 0)
        {
            rb.linearDamping = groundDrag; // Wrijving op de grond
        }
        else
        {
            rb.linearDamping = 0f; // Geen wrijving tijdens beweging
        }
    }
}
