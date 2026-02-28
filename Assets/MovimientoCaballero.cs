using UnityEngine;

public class MovimientoCaballero : MonoBehaviour
{
    public float velocidad = 5f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float movimiento = 0f;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            movimiento = 1f;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            movimiento = -1f;

        rb.linearVelocity = new Vector2(movimiento * velocidad, rb.linearVelocity.y);
    }
} 