using UnityEngine;

public class FlipEnemigo : MonoBehaviour
{
    private SpriteRenderer sprite;
    private float posicionXAnterior;

    private void Start()
    {
        posicionXAnterior = transform.parent.position.x;
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        //moviendo hacia la derecha
        sprite.flipX = posicionXAnterior < transform.position.x;

        //Actualizar posición anterior
        posicionXAnterior = transform.position.x;
    }
}
