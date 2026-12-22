using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class MushroomThrower : MonoBehaviour
{
    public GameObject mushroomPrefab;
    public Transform throwPoint;
    public float throwForce = 12f;
    public float throwUpBias = 3f;
    public float throwPointOffset = 0.5f;
    public float moveThreshold = 0.001f; // how much x movement counts as "moved"

    [Header("Layer")]
    public string playerLayerName = "Player";
    public string mushroomLayerName = "Mushroom";

    [Header("Input")]
    [Tooltip("Gamepad button that throws. ButtonWest = X / Square.")]
    public GamepadButton throwButton = GamepadButton.West;
    public bool throwWithKeyboard = true;
    public Key keyboardThrowKey = Key.E;

    float lastFacing = 1f;
    float lastX;

    void Awake()
    {
        if (throwPoint == null)
        {
            var go = new GameObject("ThrowPoint");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(throwPointOffset, 0f, 0f);
            throwPoint = go.transform;
        }

        lastX = transform.position.x;

        int playerLayer = LayerMask.NameToLayer(playerLayerName);
        int mushroomLayer = LayerMask.NameToLayer(mushroomLayerName);
        if (playerLayer >= 0 && mushroomLayer >= 0)
            Physics2D.IgnoreLayerCollision(mushroomLayer, playerLayer, true);
        else
            Debug.LogWarning("Layer names don't match your project — check Player/Mushroom layers.");
    }

    void Update()
    {
        // derive facing from actual position change, not input
        float dx = transform.position.x - lastX;
        if (Mathf.Abs(dx) > moveThreshold)
            lastFacing = Mathf.Sign(dx);
        lastX = transform.position.x;

        // Gamepad throw
        var pad = Gamepad.current;
        if (pad != null && pad[throwButton].wasPressedThisFrame)
            Throw();

        // Keyboard throw
        if (throwWithKeyboard)
        {
            var kb = Keyboard.current;
            if (kb != null && kb[keyboardThrowKey].wasPressedThisFrame)
                Throw();
        }
    }

    // Kept for Input Actions / SendMessage / UI buttons.
    public void OnThrow()
    {
        Throw();
    }

    void Throw()
    {
        if (mushroomPrefab == null)
        {
            Debug.LogWarning("Mushroom prefab not assigned on " + name);
            return;
        }

        throwPoint.localPosition = new Vector3(throwPointOffset * lastFacing, 0f, 0f);

        GameObject m = Instantiate(mushroomPrefab, throwPoint.position, Quaternion.identity);
        Rigidbody2D rb = m.GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(lastFacing * throwForce, throwUpBias);
    }
}