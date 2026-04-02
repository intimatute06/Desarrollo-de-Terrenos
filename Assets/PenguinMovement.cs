using UnityEngine;

public class PenguinMovement : MonoBehaviour
{
    public float speed = 0.000001f;
    public float distance = 2f;

    private Vector3 startPos;
    private Animator animator;

    void Start()
    {
        startPos = transform.position;
        animator = GetComponent<Animator>();

        // Activa la animacion de caminar desde el inicio
        if (animator != null)
        {
            animator.SetFloat("Vert", 1f);
            animator.SetFloat("State", 1f);
        }
    }

    void Update()
    {
        // Movimiento de izquierda a derecha
        float x = Mathf.Sin(Time.time * speed) * distance;
        float newX = startPos.x + x;

        // Raycast para pegarse al suelo
        RaycastHit hit;
        Vector3 rayOrigin = new Vector3(newX, transform.position.y + 5f, startPos.z);

        float newY = startPos.y;
        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, 20f))
        {
            newY = hit.point.y;
        }

        transform.position = new Vector3(newX, newY, startPos.z);

        // Rota hacia donde se mueve
        float direction = Mathf.Cos(Time.time * speed);
        if (direction > 0)
            transform.rotation = Quaternion.Euler(0, 90, 0);
        else
            transform.rotation = Quaternion.Euler(0, -90, 0);
    }
}