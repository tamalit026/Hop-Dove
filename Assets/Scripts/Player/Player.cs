using System;
using UnityEngine;

// TP2 - Itamar Graterol
public sealed class Player : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private int maxHealth;
    [SerializeField] private PlayerStats startingStats = new PlayerStats(100, 100, 5f, 5f);

    [SerializeField] private float damageMultiplier = 1f;
    [SerializeField] private float coinsMultiplier = 1.0f;
    [SerializeField] private bool isInvulnerable = false;

    public int Health => health;
    public int MaxHealth => maxHealth;

    public float DamageMultiplier
    {
        get => damageMultiplier;
        private set => damageMultiplier = value;
    }

    public float CoinsMultiplier
    {
        get => coinsMultiplier;
        private set => coinsMultiplier = value;
    }

    public bool IsInvulnerable
    {
        get => isInvulnerable;
        private set => isInvulnerable = value;
    }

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

        maxHealth = startingStats.MaxHealth;
        health = Mathf.Clamp(startingStats.Health, 0, maxHealth);

        if (MovementComponent != null)
        {
            MovementComponent.Initialize(
                startingStats.MovementSpeed,
                startingStats.JumpForce
            );
        }
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(health, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable) return;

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
        int finalAmount = Mathf.RoundToInt(amount * coinsMultiplier);

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(finalAmount);
        }
    }

    public bool IsAlive()
    {
        return health > 0;
    }

    public float GetHealthPercentage()
    {
        if (maxHealth <= 0)
            return 0f;

        return (float)health / maxHealth;
    }
}