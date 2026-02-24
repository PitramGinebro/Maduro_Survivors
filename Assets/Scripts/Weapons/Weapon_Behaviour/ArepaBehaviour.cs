using UnityEngine;

public class ArepaBehaviour : ProjectileWeaponBehavoiur
{
    ArepaController ac;
    Vector2 moveDirection;

    protected override void Start()
    {
        base.Start();
        ac = FindFirstObjectByType<ArepaController>();
    }

    public void DirectionChecker(Vector2 dir)
    {
        moveDirection = dir;

        if (moveDirection == Vector2.zero)
        {
            moveDirection = Vector2.right;
        }
        
        // Opcional: Fer que l'Arepa giri mentre vola (molt típic de Vampire Survivors)
        // transform.Rotate(0, 0, 500 * Time.deltaTime); // Això aniria a l'Update
    }

    void Update()
    {
        if (ac != null)
        {
            transform.position += (Vector3)moveDirection * ac.speed * Time.deltaTime;
        }
    }

    // --- SISTEMA DE DANY PER A L'AREPA ---
    private void OnTriggerEnter2D(Collider2D col)
    {
        // Comprovem si hem xocat amb un enemic
        if (col.CompareTag("Enemy"))
        {
            EnemyStats enemy = col.GetComponent<EnemyStats>();
            
            // Si l'enemic té el script de vida i el controlador de l'arepa existeix
            if (enemy != null && ac != null)
            {
                // Apliquem el dany guardat a l'ArepaController
                enemy.TakeDamage(ac.damage);
                
                // Destruïm l'arepa en impactar
                Destroy(gameObject);
            }
        }
    }
}