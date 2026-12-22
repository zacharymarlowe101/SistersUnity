using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MushroomSettle : MonoBehaviour
{
    public float settleSpeed = 0.3f;
    public float settleTime = 0.6f;
    float timer;

    void Update()
    {
        var rb = GetComponent<Rigidbody2D>();
        if (rb.linearVelocity.magnitude < settleSpeed)
        {
            timer += Time.deltaTime;
            if (timer >= settleTime)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.bodyType = RigidbodyType2D.Static; // stays put, keeps glowing
            }
        }
        else timer = 0f;
    }
}