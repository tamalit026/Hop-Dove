using Unity.VisualScripting;
using UnityEngine;

//TPFinal - Itamar Graterol
public sealed class Ant : MonoBehaviour, IInteractable
{
    [SerializeField] private int value = 10;
    public void Interact(Player player)
    {
        if (player == null) return;

        AudioManager.Instance.PlaySFX(SoundEffect.PickupCoin);
        player.AddScore(value);

        Destroy(gameObject);
    }
}
