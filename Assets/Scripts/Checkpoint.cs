using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Killbox killbox;

    void Awake()
    {
        if (killbox == null)
        {
            killbox = FindObjectOfType<Killbox>();
        }
    }

    public void CheckpointActivated()
    {
        killbox.respawnPosition = transform.position;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        CheckpointActivated();
    }
}
