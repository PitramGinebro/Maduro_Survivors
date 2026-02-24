using UnityEngine;

public class FirewalkController : WeaponController
{
    protected override void Attack()
    {
        base.Attack();
        // Instanciem el foc (el prefab)
        GameObject spawnedFire = Instantiate(prefab);
        
        // El posem exactament on està el jugador en aquest moment
        spawnedFire.transform.position = transform.position;

        // NO fem "spawnedFire.transform.parent = transform"
        // Així el foc es queda quiet al món i tu pots seguir caminant.
    }
}