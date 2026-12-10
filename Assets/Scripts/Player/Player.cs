using System;
using UnityEngine;

// TPFinal - Itamar Graterol
public sealed class Player : MonoBehaviour
{
    [SerializeField] private int health = 100;
    [SerializeField] private int maxHealth = 100;
    public float DamageMultiplier { get; private set; } = 1f;
    public float CoinsMultiplier { get; private set; } = 1f;
    public bool IsInvulnerable { get; private set; } = false;
    public void SetDamageMultiplier(float value)
    {
        DamageMultiplier = value;
    }
    public void SetCoinsMultiplier(float value)
    {
        CoinsMultiplier = value;
    }
    public void SetInvulnerable(bool value)
    {
        IsInvulnerable = value;
    }

    public PlayerMovement MovementComponent { get; private set; }
    public PlayerAttack AttackComponent { get; private set; }
    public PlayerController ControlComponent { get; private set; }

    private Animator animator;

    public static event Action<int, int> OnHealthChanged;
    public static event Action OnPlayerDied;

    private void Awake()
    {
        MovementComponent = GetComponent<PlayerMovement>();
        AttackComponent = GetComponent<PlayerAttack>();
        ControlComponent = GetComponent<PlayerController>();

        animator = GetComponent<Animator>();

        health = Mathf.Clamp(health, 0, maxHealth);
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(health, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (IsInvulnerable) return;

        health = Mathf.Max(0, health - damage);

        OnHealthChanged?.Invoke(health, maxHealth);

        AudioManager.Instance.PlaySFX(SoundEffect.TakeDamage);

        if (health <= 0)
        {
            if (animator != null)
                animator.SetTrigger("Dead");

            OnPlayerDied?.Invoke();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerDefeat();
            }
        }
        else
        {
            if (animator != null)
                animator.SetTrigger("Hurt");
        }
    }

    public void Heal(int amount)
    {
        health = Mathf.Min(maxHealth, health + amount);
        OnHealthChanged?.Invoke(health, maxHealth);
    }

    public void AddScore(int amount)
    {
        int finalAmount = Mathf.RoundToInt(amount * CoinsMultiplier);

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(finalAmount);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        IInteractable interactable = other.GetComponentInParent<IInteractable>();

        if (interactable != null) interactable.Interact(this);
    }
}