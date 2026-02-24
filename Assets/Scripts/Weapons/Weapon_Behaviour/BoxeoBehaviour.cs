using UnityEngine;

public class BoxeoBehaviour : ProjectileWeaponBehavoiur
{
    BoxeoController ac;
    Vector2 moveDirection; // Variable para guardar la direcci�n de esta arepa espec�fica

    protected override void Start()
    {
        base.Start();
        ac = FindFirstObjectByType<BoxeoController>();
    }

    // Este es el m�todo que llama el ArepaController al instanciar
    public void DirectionChecker(Vector2 dir)
    {
        moveDirection = dir;

        // Si el jugador est� quieto (dir es 0,0), podemos darle una direcci�n por defecto
        if (moveDirection == Vector2.zero)
        {
            moveDirection = Vector2.right; // Dispara a la derecha por defecto
        }
    }

    void Update()
    {
        // Usamos moveDirection que recibimos del controlador
        // Y a�adimos una comprobaci�n de seguridad por si 'ac' es nulo
        if (ac != null)
        {
            transform.position += (Vector3)moveDirection * ac.speed * Time.deltaTime;
        }
    }
}
