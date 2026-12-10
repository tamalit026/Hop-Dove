using UnityEngine;

//TPFinal - Eileen Moscovich
public enum GameState
{
    MainMenu,
    Playing,
    Victory,
    Defeat
}

public enum SoundEffect
{
    Jump,
    Attack,
    TakeDamage,
    PickupCoin,
    Heal,
    PowerUp,
    Victory,
    Defeat,
    Hover
}

[System.Serializable]
public struct EnemyStats
{
    public int Health;
    public int Damage;
    public float MoveSpeed;
    public float DetectionRange;

    public EnemyStats(int health, int damage, float moveSpeed, float detectionRange)
    {
        Health = health;
        Damage = damage;
        MoveSpeed = moveSpeed;
        DetectionRange = detectionRange;
    }
}

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<T>();

                if (_instance == null)
                {
                    GameObject go = new GameObject(typeof(T).Name);
                    _instance = go.AddComponent<T>();
                }
            }

            return _instance;
        }
    }

    protected virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = this as T;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }
}
public static class TransformExtensions
{
    public static bool IsInRange(
        this Transform source,
        Transform target,
        float range)
    {
        if (source == null || target == null || range < 0f)
            return false;

        return Vector2.Distance(
            source.position,
            target.position) <= range;
    }
}
