using UnityEngine;

//TPFinal - Itamar Graterol

public sealed class Dragonfly : MonoBehaviour, IInteractable
{
    [SerializeField] private PowerUp powerUp;
    public void Interact(Player player)
    {
        if (powerUp == null || player == null) return;

        powerUp.Activate(player);
    }
}
