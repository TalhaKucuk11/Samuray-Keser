using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    private Animator anim;
    private bool isDead = false;
    private bool isInExecutionMode = false;

    [Header("Knockback")]
    public float knockbackForce = 6f;
    public float heavyKnockbackForce = 14f; // Ağır vuruş
    private Rigidbody2D rb;

    [Header("Execution")]
    public float executionThreshold = 0.25f; // %25 canın altı = infaz modu
    public GameObject executionIndicator;    // İsteğe bağlı: kırmızı ikon vs

    public static event System.Action OnAnyEnemyDied;
    public bool IsExecutable => isInExecutionMode && !isDead;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int damage, Vector2 attackerPos)
    {
        if (isDead) return;

        currentHealth -= damage;

        // Execution modundaysa ağır knockback
        float force = isInExecutionMode ? heavyKnockbackForce : knockbackForce;
        Vector2 direction = (Vector2)transform.position - attackerPos;
        rb.linearVelocity = new Vector2(direction.normalized.x * force, 3f);

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        // Execution modu kontrolü
        float healthPercent = (float)currentHealth / maxHealth;
        if (healthPercent <= executionThreshold && !isInExecutionMode)
        {
            EnterExecutionMode();
        }

        anim.SetTrigger("Hurt");
        if (SoundManager.Instance != null) SoundManager.Instance.PlayEnemyHit();
    }

    // Oyuncu execution tuşuna bastığında PlayerController'dan çağrılır
    public void ExecuteEnemy(Vector2 attackerPos)
    {
        if (!IsExecutable) return;

        isDead = true;

        Vector2 direction = (Vector2)transform.position - attackerPos;
        rb.linearVelocity = new Vector2(direction.normalized.x * heavyKnockbackForce * 1.5f, 5f);

        anim.Play("Enemy_Death");
        if (SoundManager.Instance != null) SoundManager.Instance.PlayDeath();

        GetComponent<Collider2D>().enabled = false;
        GetComponent<EnemyAI>().enabled = false;
        rb.simulated = false;

        OnAnyEnemyDied?.Invoke();
        Destroy(gameObject, 3f);

        Debug.Log("EXECUTION!");
    }

    void EnterExecutionMode()
    {
        isInExecutionMode = true;
        anim.SetBool("IsExecutable", true);

        // Yavaşla, sendeleyerek yürü
        GetComponent<EnemyAI>().moveSpeed *= 0.5f;

        if (executionIndicator != null)
            executionIndicator.SetActive(true);

        Debug.Log(gameObject.name + " infaz moduna girdi!");
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        anim.Play("Enemy_Death");
        if (SoundManager.Instance != null) SoundManager.Instance.PlayDeath();

        GetComponent<Collider2D>().enabled = false;
        GetComponent<EnemyAI>().enabled = false;
        rb.simulated = false;

        OnAnyEnemyDied?.Invoke();
        Destroy(gameObject, 3f);
    }
}