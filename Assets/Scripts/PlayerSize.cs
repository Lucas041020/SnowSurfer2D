using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerControler))]
public class PlayerSize : MonoBehaviour
{
    [SerializeField] private BoxCollider2D feetCollider;

    private Rigidbody2D rb;
    private PlayerControler player;
    private Vector3 initialScale;

    private float currentMultiplier = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GetComponent<PlayerControler>();

        initialScale = transform.localScale;

        if (feetCollider == null)
        {
            Debug.LogError(
                "Asigna el collider de los pies en PlayerSize.",
                this
            );
        }
    }

    public void ShrinkTo(float multiplier)
    {
        if (feetCollider == null ||
            !feetCollider.enabled ||
            !rb.simulated ||
            !player.CanControlPlayer)
        {
            return;
        }

        multiplier = Mathf.Clamp(multiplier, 0.1f, 1f);

        // Este componente solo permite encoger.
        // También evita aplicar otra vez el mismo tamaño.
        if (multiplier >= currentMultiplier)
        {
            return;
        }

        // Punto inferior central del collider de los pies.
        Vector3 localFootPoint = new Vector3(
            feetCollider.offset.x,
            feetCollider.offset.y - feetCollider.size.y / 2f,
            0f
        );

        Vector3 previousFootPosition =
            feetCollider.transform.TransformPoint(localFootPoint);

        // El tamaño siempre se calcula respecto al inicial.
        transform.localScale = new Vector3(
            initialScale.x * multiplier,
            initialScale.y * multiplier,
            initialScale.z
        );

        Vector3 resizedFootPosition =
            feetCollider.transform.TransformPoint(localFootPoint);

        // Compensamos el desplazamiento causado por encoger.
        rb.position += (Vector2)(
            previousFootPosition - resizedFootPosition
        );

        currentMultiplier = multiplier;
    }
}
