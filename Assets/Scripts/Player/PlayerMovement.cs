using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    Rigidbody2D rb;

    // IMPORTANTE: Añadimos 'public' para que ArepaController pueda leerlo
    public Vector2 moveDir;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            float x = 0;
            float y = 0;

            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y = 1;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y = -1;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x = -1;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x = 1;

            moveDir = new Vector2(x, y).normalized;
        }
    }

    void FixedUpdate()
    {
        // En Unity 2023+ se usa linearVelocity, en anteriores rb.velocity
        rb.linearVelocity = moveDir * moveSpeed;
    }
}