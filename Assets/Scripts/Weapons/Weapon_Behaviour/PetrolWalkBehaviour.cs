using UnityEngine;

public class PetrolWalkBehaviour : MeleeBehaviour 
{
    public float lifespan = 2f; 
    public float damagePerSecond = 5f; // Mal que fa el foc
    float timer;

    void Start()
    {
        timer = lifespan;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Destroy(gameObject);
        }
    }

    // Fem servir OnTriggerStay2D per fer mal continu
    private void OnTriggerStay2D(Collider2D col)
    {
        if (col.CompareTag("Enemy"))
        {
            // Busquem el component de vida de l'enemic
            EnemyStats enemy = col.GetComponent<EnemyStats>();
            
            if (enemy != null)
            {
                // Fem mal proporcional al temps (perquè és un foc continu)
                enemy.TakeDamage(damagePerSecond * Time.deltaTime);
            }
        }
    }
}