using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class SizePortal : MonoBehaviour
{
    [SerializeField, Range(0.1f, 1f)]
    private float sizeMultiplier = 0.5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;

        if (body == null || !body.CompareTag("Player"))
        {
            return;
        }

        if (body.TryGetComponent<PlayerSize>(out var playerSize))
        {
            playerSize.ShrinkTo(sizeMultiplier);
        }
    }
}