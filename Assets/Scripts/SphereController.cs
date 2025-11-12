using UnityEngine;
using UnityEngine.InputSystem; // new input system

public class SphereController : MonoBehaviour
{
    // ── Movement by mouse drag (your original idea) ─────────────────────────────
    private Vector3 initialPosition;

    [Header("References")]
    [SerializeField] private Rigidbody rigidBody;
    private Renderer rend;
    private SphereCollider sphereCol;

    [Header("Mouse Drag Settings")]
    [SerializeField] private float dragForceMultiplier = 0.1f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private LayerMask groundMask = ~0;    // what counts as ground
    [SerializeField] private float groundCheckExtra = 0.05f;

    void Awake()
    {
        if (rigidBody == null)
            rigidBody = GetComponentInChildren<Rigidbody>();

        rend = GetComponentInChildren<Renderer>();
        sphereCol = GetComponentInChildren<SphereCollider>();
    }

    void Update()
    {
        // --- Mouse drag to push the ball ---
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                initialPosition = Mouse.current.position.ReadValue();
            }
            else if (Mouse.current.leftButton.isPressed)
            {
                Vector2 currentPosition = Mouse.current.position.ReadValue();
                Vector2 delta = currentPosition - (Vector2)initialPosition;

                // Apply force in XZ plane (scaled so it’s controllable)
                rigidBody.AddForce(new Vector3(delta.x, 0f, delta.y) * dragForceMultiplier, ForceMode.Force);

                initialPosition = currentPosition;
            }
        }

        // --- Jump on Space ---
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (IsGrounded())
            {
                // zero out small downward velocity so jump feels snappy
                var v = rigidBody.linearVelocity;
                if (v.y < 0f) v.y = 0f;
                rigidBody.linearVelocity = v;

                rigidBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }

        // --- Change color on C ---
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            ChangeColor();
        }
    }

    bool IsGrounded()
    {
        // Raycast just below the sphere to detect ground
        float radius = sphereCol ? sphereCol.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z) : 0.5f;
        float dist = radius + groundCheckExtra;
        return Physics.Raycast(transform.position, Vector3.down, dist, groundMask, QueryTriggerInteraction.Ignore);
    }

    void ChangeColor()
    {
        if (rend == null) return;

        // Use an instance material so we don't affect shared material
        var mat = rend.material;
        mat.color = Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.6f, 1f); // vibrant, not too dark
    }
}