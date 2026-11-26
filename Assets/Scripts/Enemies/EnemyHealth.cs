using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int startingHealth = 3;
    [SerializeField] private GameObject robotExplosionVFX;

    private int currentHealth;

    GameManager gameManager;

    private void Awake()
    {
        currentHealth = startingHealth;
    }

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        gameManager.AdjustEnemiesLeftUI(1);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Instantiate(robotExplosionVFX, transform.position, Quaternion.identity);
        gameManager.AdjustEnemiesLeftUI(-1);
        Destroy(this.gameObject);
    }

    public void SelfDestruct()
    {
        Die();
    }
}
