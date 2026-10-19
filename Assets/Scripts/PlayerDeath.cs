using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField, Min(0.1f)]
    private float maxFallDistance = 6f;

    [SerializeField] private LevelFlow levelFlow;
    [SerializeField] private LayerMask wallLayers;

    [SerializeField, Range(0f, 15f)] 
    private float wallToleranceDegrees = 5f;

    private Animator animator;
    private float lastGroundY;

    private static readonly int DieTrigger =
        Animator.StringToHash("Die");

    private void Start()
    {
        lastGroundY = transform.position.y;

        // CharacterLoader ya ha seleccionado el personaje en Awake.
        animator = GetComponentInChildren<Animator>();
    }

    private void LateUpdate()
    {
        if (!levelFlow.IsPlaying) return;

        float fallDistance = lastGroundY - transform.position.y;

        if (fallDistance >= maxFallDistance)
        {
            Die();
        }
    }

    public void RegisterGroundHeight(float groundY)
    {
        if (!levelFlow.IsPlaying) return;

        lastGroundY = groundY;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!levelFlow.IsPlaying) return;

        if (other.GetComponentInParent<DeadlyHazard>() != null)
        {
            Die();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!levelFlow.IsPlaying) return;

        // Conservamos la muerte por contacto con peligros.
        if (collision.collider.GetComponentInParent<DeadlyHazard>() != null)
        {
            Die();
            return;
        }

        CheckWallCollision(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckWallCollision(collision);
    }

    private void CheckWallCollision(Collision2D collision)
    {
        if (!levelFlow.IsPlaying) return;

        // Solo comprobamos las capas elegidas en el Inspector.
        int otherLayer = collision.collider.gameObject.layer;

        if ((wallLayers.value & (1 << otherLayer)) == 0)
        {
            return;
        }

        float minHorizontalNormal = Mathf.Cos(
            wallToleranceDegrees * Mathf.Deg2Rad
        );

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal;

            // Una normal casi horizontal corresponde
            // a una superficie casi vertical.
            if (Mathf.Abs(normal.x) >= minHorizontalNormal)
            {
                Die();
                return;
            }
        }
    }

    [ContextMenu("Probar muerte")]
    public void Die()
    {
        if (!Application.isPlaying) return;
        if (!levelFlow.TryBeginDeath()) return;

        if (animator == null ||
            animator.runtimeAnimatorController == null)
        {
            Debug.LogError(
                "No se ha encontrado un Animator configurado " +
                "para reproducir la muerte.",
                this
            );

            levelFlow.FinishDeath();
            return;
        }

        animator.SetTrigger(DieTrigger);
    }

    public void OnDeathAnimationFinished()
    {
        levelFlow.FinishDeath();
    }
}