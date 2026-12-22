using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class SpringboardAbility : MonoBehaviour
{
    [Header("Placement")]
    [SerializeField] private float spawnOffsetY = -0.5f;   // below the player's center
    [SerializeField] private float spawnOffsetX = 0f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;        // set this in the Inspector
    [SerializeField] private float groundCheckDistance = 5f; // how far down to look
    [SerializeField] private float minClearance = 1f;      // required gap below the player

    [Header("Activation")]
    [SerializeField] private float freezeDuration = 0.12f;
    [SerializeField] private float groundJumpVelocity = 12f;
    [SerializeField] private float airHopVelocity = 4f;

    private Rigidbody2D rb;
    private GameObject springboardPrefab;
    private MagicSpringboard sourcePickup;
    private bool hasAbility;
    private float freezeTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (freezeTimer > 0f) freezeTimer -= Time.deltaTime;

        if (!hasAbility) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.cKey.wasPressedThisFrame)
            UseAbility();
    }

    public void GrantAbility(MagicSpringboard pickup, GameObject prefab)
    {
        sourcePickup = pickup;
        springboardPrefab = prefab;
        hasAbility = true;
    }

    private bool HasRoomBelow()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            groundCheckDistance,
            groundLayer);

        // No ground within range = plenty of room
        if (hit.collider == null) return true;

        // Ground found — check the gap between the player and it
        return hit.distance >= minClearance;
    }

    private void UseAbility()
    {
        if (!hasAbility || springboardPrefab == null) return;

        // Don't spawn if there isn't enough space below
        if (!HasRoomBelow()) return;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        freezeTimer = freezeDuration;

        bool grounded = Mathf.Abs(rb.linearVelocity.y) < 0.1f;
        float jumpVel = grounded ? groundJumpVelocity : airHopVelocity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpVel);

        Vector3 pos = transform.position + new Vector3(spawnOffsetX, spawnOffsetY, 0f);
        GameObject sb = Instantiate(springboardPrefab, pos, Quaternion.identity);

        var temp = sb.GetComponent<TemporarySpringboard>();
        if (temp == null) temp = sb.AddComponent<TemporarySpringboard>();
        temp.Init(sourcePickup);

        hasAbility = false;
        sourcePickup = null;
        springboardPrefab = null;
    }
}
