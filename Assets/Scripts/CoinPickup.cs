using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class CoinPickup : MonoBehaviour
{
    private CoinManager coinManager;
    private bool collected;

    private void Reset()
    {
        GetComponent<CircleCollider2D>().isTrigger = true;
    }

    public void Initialize(CoinManager manager)
    {
        coinManager = manager;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || coinManager == null) return;

        Rigidbody2D body = other.attachedRigidbody;

        if (body == null || !body.CompareTag("Player"))
        {
            return;
        }

        if (!coinManager.TryCollect(this))
        {
            return;
        }

        collected = true;
        gameObject.SetActive(false);
    }
}
