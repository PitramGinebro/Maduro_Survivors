using UnityEngine;

public class NotaBehaviour : ProjectileWeaponBehavoiur
{
    // He canviat ArepaController per NotaController perquè cada arma tingui el seu
    NotaController nc;
    Vector2 moveDirection;

    protected override void Start()
    {
        base.Start();
        nc = FindFirstObjectByType<NotaController>();
    }

    public void DirectionChecker(Vector2 dir)
    {
        moveDirection = dir;

        if (moveDirection == Vector2.zero)
        {
            moveDirection = Vector2.right;
        }

        // Les notes solen ser més "caòtiques", opcionalment podries fer que rotin:
        // transform.Rotate(0, 0, 200 * Time.deltaTime);
    }

    void Update()
    {
        if (nc != null)
        {
            transform.position += (Vector3)moveDirection * nc.speed * Time.deltaTime;
        }
    }

    // --- LÒGICA DE DANY ---
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemy"))
        {
            EnemyStats enemy = col.GetComponent<EnemyStats>();
            
            if (enemy != null && nc != null)
            {
                // Apliquem el dany definit al NotaController
                enemy.TakeDamage(nc.damage);
                
                // Destruïm la nota en xocar
                Destroy(gameObject);
            }
        }
    }
}