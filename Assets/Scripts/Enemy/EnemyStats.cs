using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public float maxHealth = 10f;
    float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        // Si la vida arriba a 0, l'enemic mor
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Aquí podries instanciar partícules o donar experiència abans de destruir-lo
        Destroy(gameObject);
    }
}