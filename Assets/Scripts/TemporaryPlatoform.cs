using System.Collections;
using UnityEngine;

public class TemporaryPlatform : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float crumbleDelay = 0.6f;   // time between touch and vanish
    [SerializeField] private float respawnDelay = 3f;     // time it stays gone

    [Header("Detection")]
    [SerializeField] private LayerMask playerLayer;       // set in Inspector
    [SerializeField] private string playerTag = "Player"; // fallback if layer left empty

    [Header("Crumble")]
    [SerializeField] private bool shakeWhileCrumbling = true;
    [SerializeField] private float shakeAmount = 0.05f;
    [SerializeField] private float shakeSpeed = 40f;

    private Collider2D[] colliders;
    private SpriteRenderer spriteRenderer;
    private Vector3 originalPos;
    private bool triggered;

    private void Awake()
    {
        colliders = GetComponentsInChildren<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        originalPos = transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (triggered) return;
        if (!IsPlayer(collision.collider)) return;

        triggered = true;
        StartCoroutine(CrumbleRoutine());
    }

    private bool IsPlayer(Collider2D col)
    {
        // Layer check first if a mask is assigned
        if (playerLayer.value != 0)
            return ((playerLayer.value & (1 << col.gameObject.layer)) != 0);

        // Fallback to tag
        return col.CompareTag(playerTag);
    }

    private IEnumerator CrumbleRoutine()
    {
        // Shake while waiting to crumble
        float t = 0f;
        while (t < crumbleDelay)
        {
            t += Time.deltaTime;
            if (shakeWhileCrumbling)
            {
                float offset = Mathf.Sin(Time.time * shakeSpeed) * shakeAmount;
                transform.position = originalPos + new Vector3(offset, 0f, 0f);
            }
            yield return null;
        }
        transform.position = originalPos;

        // Disappear
        SetActiveState(false);

        // Wait, then come back
        yield return new WaitForSeconds(respawnDelay);

        SetActiveState(true);
        triggered = false;
    }

    private void SetActiveState(bool active)
    {
        foreach (var c in colliders)
            if (c != null) c.enabled = active;

        if (spriteRenderer != null)
            spriteRenderer.enabled = active;
    }
}
