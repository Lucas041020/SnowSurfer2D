using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private PlayerDeath playerDeath;

    private void Awake()
    {
        playerDeath = GetComponentInParent<PlayerDeath>();
    }

    public void DeathAnimationFinished()
    {
        if (playerDeath != null)
        {
            playerDeath.OnDeathAnimationFinished();
        }
    }
}
