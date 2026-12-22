using UnityEngine;

[RequireComponent(typeof(Springboard))]
public class TemporarySpringboard : MonoBehaviour
{
    private MagicSpringboard sourcePickup;

    public void Init(MagicSpringboard pickup)
    {
        sourcePickup = pickup;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<PlayerController>(out _)) return;

        // The Springboard's own trigger fires on the same event; destroy after this frame
        if (sourcePickup != null) sourcePickup.OnAbilityUsed();
        Destroy(gameObject, 0.05f);
    }
}
