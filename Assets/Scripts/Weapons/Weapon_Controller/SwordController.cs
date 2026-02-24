using UnityEngine;

public class SwordController : WeaponController
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }

    
    protected override void Attack()
    {
        base.Attack();
        GameObject spawnedAura = Instantiate(prefab);
        spawnedAura.transform.position = transform.position;
        spawnedAura.transform.parent = transform;
    }
}
