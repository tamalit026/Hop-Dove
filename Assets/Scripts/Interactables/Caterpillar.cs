using UnityEngine;

//TPFinal - Itamar Graterol

public sealed class Caterpillar : MonoBehaviour, IInteractable
{
    [SerializeField] private int healAmount = 25;
    public void Interact(Player player)
    {
        if (player == null) return;

        AudioManager.Instance.PlaySFX(SoundEffect.Heal);
        player.Heal(healAmount);

        Destroy(gameObject);
    }
}
