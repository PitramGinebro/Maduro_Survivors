using UnityEngine;

public class AkBehaviour : ProjectileWeaponBehavoiur 
{
    AkController ac;
    Vector2 moveDirection;

    protected override void Start()
    {
        base.Start();
        // Busquem el controlador per saber la velocitat i el dany
        ac = FindFirstObjectByType<AkController>();
    }

    public void DirectionChecker(Vector2 dir)
    {
        moveDirection = dir;

        if (moveDirection == Vector2.zero)
        {
            moveDirection = Vector2.right;
        }

        // Girar la bala cap a la direcció del tret
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void Update()
    {
        if (ac != null)
        {
            // Es mou segons la velocitat definida al controlador
            transform.position += (Vector3)moveDirection * ac.speed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        // Si toca un enemic...
        if (col.CompareTag("Enemy"))
        {
            EnemyStats enemy = col.GetComponent<EnemyStats>();
            if (enemy != null && ac != null)
            {
                // Apliquem el dany que té l'AK
                enemy.TakeDamage(ac.damage);
                
                // Destruïm la bala
                Destroy(gameObject);
            }
        }
    }
}