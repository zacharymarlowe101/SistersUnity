using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MagicSpringboard : MonoBehaviour
{
    [Header("Ability")]
    [SerializeField] private GameObject springboardPrefab;
    [SerializeField] private float respawnDelay = 1f;   // 0 = reappear immediately after use

    private SpriteRenderer sr;
    private Collider2D col;
    private bool available = true;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!available) return;
        if (!other.TryGetComponent<PlayerController>(out var player)) return;

        var ability = other.GetComponent<SpringboardAbility>();
        if (ability == null) return;

        ability.GrantAbility(this, springboardPrefab);
        SetAvailable(false);
    }

    public void SetAvailable(bool value)
    {
        available = value;
        if (sr != null) sr.enabled = value;
        if (col != null) col.enabled = value;
    }

    public void OnAbilityUsed()
    {
        if (respawnDelay <= 0f) SetAvailable(true);
        else Invoke(nameof(Respawn), respawnDelay);
    }

    private void Respawn() => SetAvailable(true);
}
