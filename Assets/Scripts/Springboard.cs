using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Springboard : MonoBehaviour
{
    [Header("Launch")]
    [SerializeField] private float launchHeight = 5f;
    [SerializeField] private float launchSpeedX = 0f;   // 0 = straight up
    [SerializeField] private float gravity = -40f;      // must match PlayerController gravity

    [Header("Feel")]
    [SerializeField] private float cooldown = 0.15f;    // prevents multi-trigger while overlapping

    private float cooldownTimer;

    private void Awake()
    {
        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    private void Update()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (cooldownTimer > 0f) return;
        if (!other.TryGetComponent<PlayerController>(out var player)) return;

        var rb = other.attachedRigidbody;
        if (rb == null) return;

        // v = sqrt(2 * |g| * h)
        float v = Mathf.Sqrt(2f * Mathf.Abs(gravity) * launchHeight);
        rb.linearVelocity = new Vector2(launchSpeedX, v);
        cooldownTimer = cooldown;

        // Reset the player's air state so double jump / wall jump are available again
        player.ResetAirState();
    }
}