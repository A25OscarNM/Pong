using UnityEngine;

public class PaController : MonoBehaviour
{
    [SerializeField] float speed = 0.1f;
    const float MAX_Y = 3.5f;
    const float MIN_Y = -3.5f;

    void Update()
    {
        if (gameObject.CompareTag("PalaDer"))
        {
            if (Input.GetKey("up") && transform.position.y < MAX_Y)
            {
                // Movimiento hacia arriba
                transform.Translate(Vector3.up * speed * Time.deltaTime);
            }
            if (Input.GetKey("down") && transform.position.y > MIN_Y)
            {
                // Movimiento hacia abajo
                transform.Translate(new Vector3(0, -speed * Time.deltaTime, 0));
            }
        }
        else if (gameObject.CompareTag("PalaIzq"))
        {
            if (Input.GetKey("w") && transform.position.y < MAX_Y)
            {
                // Movimiento hacia arriba
                transform.Translate(Vector3.up * speed * Time.deltaTime);
            }
            if (Input.GetKey("s") && transform.position.y > MIN_Y)
            {
                // Movimiento hacia abajo
                transform.Translate(new Vector3(0, -speed * Time.deltaTime, 0));
            }
        }
    }
}