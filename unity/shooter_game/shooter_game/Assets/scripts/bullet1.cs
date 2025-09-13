using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bullet1 : MonoBehaviour
{
    public float lifetime = 2f;
    public float gravityMultiplier = 0.2f;
    public float gravityOnHitMultiplier = 1f;

    private Rigidbody rb;
    private bool hasCollided = false;

    public float damage = 25f;

    // ?? Optional fix if model points sideways (e.g., along X instead of Z)
    public Vector3 modelForwardOffset = new Vector3(0, 90, 0); // Try (0, 90, 0) if needed

    void Start()
    {   
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;

            // ?? Rotate bullet to face its velocity direction (assuming velocity already set)
            if (rb.linearVelocity != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(rb.linearVelocity) * Quaternion.Euler(modelForwardOffset);
            }
        }

        Destroy(gameObject, lifetime);
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            float gravityToApply = hasCollided ? gravityOnHitMultiplier : gravityMultiplier;
            rb.AddForce(Physics.gravity * gravityToApply, ForceMode.Acceleration);

            // ?? Update rotation while flying (optional, makes it follow arc)
            if (!hasCollided && rb.linearVelocity.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(rb.linearVelocity) * Quaternion.Euler(modelForwardOffset);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasCollided) return;
        hasCollided = true;

        var enemy = collision.gameObject.GetComponentInParent<EnemyController>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        var boss = collision.gameObject.GetComponentInParent<EnemyAI>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
        }

        var player = collision.gameObject.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }

        Destroy(gameObject, 0.05f);
    }
}
