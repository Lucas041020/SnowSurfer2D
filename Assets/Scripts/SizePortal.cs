using UnityEngine;

public class SizePortal : MonoBehaviour
{
    [SerializeField] private float sizeMultiplier = 0.5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.localScale = Vector3.one * sizeMultiplier;
        }
    }
}
