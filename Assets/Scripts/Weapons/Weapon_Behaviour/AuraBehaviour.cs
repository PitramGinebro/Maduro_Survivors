using UnityEngine;

public class AuraBehaviour : MeleeBehaviour
{
    AuraController auraController;

    protected override void Start()
    {
        base.Start();
        // Busquem el controlador per saber quant de dany fa l'aura
        auraController = FindFirstObjectByType<AuraController>();
    }

    private void OnTriggerStay2D(Collider2D col)
    {
        // Si un enemic està DINS de l'aura
        if (col.CompareTag("Enemy"))
        {
            EnemyStats enemy = col.GetComponent<EnemyStats>();
            
            if (enemy != null && auraController != null)
            {
                // Fem mal proporcional al temps (Damage per segon)
                // Multipliquem per Time.deltaTime perquè no morin instantàniament
                enemy.TakeDamage(auraController.damage * Time.deltaTime);
            }
        }
    }
}