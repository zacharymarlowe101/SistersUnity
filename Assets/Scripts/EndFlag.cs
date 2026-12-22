using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class EndFlag : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string nextSceneName;

    [Header("Feel")]
    [SerializeField] private float loadDelay = 0f;   // seconds before loading

    private bool triggered;

    private void Awake()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.TryGetComponent<PlayerController>(out _)) return;
        if (string.IsNullOrEmpty(nextSceneName)) return;

        triggered = true;

        if (loadDelay <= 0f) SceneManager.LoadScene(nextSceneName);
        else Invoke(nameof(Load), loadDelay);
    }

    private void Load() => SceneManager.LoadScene(nextSceneName);
}