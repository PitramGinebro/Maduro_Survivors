using UnityEngine;

public class ArepaController : WeaponController
{
    // 1. Declaramos la referencia al script de movimiento
    public PlayerMovement pm;

    protected override void Start()
    {
        base.Start();

        // 2. Buscamos al jugador automáticamente si no lo asignaste en el Inspector
        if (pm == null)
        {
            pm = FindFirstObjectByType<PlayerMovement>();
        }
    }

    protected override void Attack()
    {
        base.Attack();

        // Verificamos que el prefab esté asignado para evitar errores
        if (prefab == null) return;

        GameObject spawnedarepa = Instantiate(prefab);
        spawnedarepa.transform.position = transform.position;

        // 3. Accedemos a pm con seguridad
        if (pm != null)
        {
            spawnedarepa.GetComponent<ArepaBehaviour>().DirectionChecker(pm.moveDir);
        }
        else
        {
            Debug.LogWarning("No se encontró PlayerMovement. Asegúrate de que el jugador tiene el script.");
        }
    }
}