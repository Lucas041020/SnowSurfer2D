using UnityEngine;

public class FinishLine : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player reached the finish line!");
            //TO_DO: Add logic to handle what happens when the player reaches the finish line (e.g., load next level, show UI, etc.)
        }
    }
}
