using UnityEngine;

public class PlayerHandler : MonoBehaviour
{
    // Current and maximum values for both the player and the enemy.
    public float Health, MaxHealth, Enemy_Health, Enemy_MaxHealth;

    [SerializeField]
    private HealthBarUI healthBar;
    [SerializeField]
    private HealthBarUI healthBar_Enemy;

    void Start()
    {
        Health = MaxHealth;
        Enemy_Health = Enemy_MaxHealth;

        healthBar.SetMaxHealth(MaxHealth);
        healthBar_Enemy.SetMaxHealth(Enemy_MaxHealth);
        healthBar.SetHealth(Health);
        healthBar_Enemy.SetHealth(Enemy_Health);
    }

    public void SetHealth(float healthChange) {
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);

        healthBar.SetHealth(Health);
    }

    public void SetEnemyHealth(float healthChange) {
        Enemy_Health += healthChange;
        Enemy_Health = Mathf.Clamp(Enemy_Health, 0, Enemy_MaxHealth);

        healthBar_Enemy.SetHealth(Enemy_Health);
    }
}
