using UnityEngine;

public class Killbox : MonoBehaviour
{
    public Vector3 respawnPosition;
    public GameObject player;
    public int killboxHeight;

    void Start()
    {
        respawnPosition = player.transform.position;
    }

    void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        if (player.transform.position.y < killboxHeight)
        {
            player.transform.position = respawnPosition;
        }
    }
}
