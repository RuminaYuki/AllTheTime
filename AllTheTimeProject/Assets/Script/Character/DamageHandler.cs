using UnityEngine;

public class DamageHandler : MonoBehaviour, IDamageable, IKnockbackReceiver
{
    [SerializeField] private float maxHealth = 3f;
    private MovementSystem movementSystem;

    private HealthSystem healthSystem;
    void Awake()
    {
        healthSystem = new HealthSystem(maxHealth);
        healthSystem.OnDied += HandleDeath;
    }
    private void Start()
    {
        movementSystem = GetComponent<MovementSystem>();
    }
    public virtual void TakeDamage(float amount)
    {
        healthSystem.TakeDamage(amount);
    }
    private void HandleDeath()
    {
        Debug.Log($"{gameObject.name} has died.");
        Destroy(gameObject);
    }
    public void ApplyKnockback(Vector2 sourcePosition, float force, float decay)
    {
        Vector2 dir = ((Vector2)transform.position - sourcePosition).normalized;
        movementSystem.ApplyForce(ForceSourceType.Knockback, dir * force, ForceApplyMode.Decay,decay);
    }
}
