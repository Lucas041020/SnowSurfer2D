using UnityEngine;

public class CrushDetector : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if(other.gameObject.layer == layerIndex)
        {
            Debug.Log("Player crushed!");
            //TO_DO: Add logic to handle what happens when the player is crushed (e.g., restart level, show UI, etc.)
        }
    }
}
