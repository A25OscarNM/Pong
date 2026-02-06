using System.Collections;
using UnityEngine;

public class BallController : MonoBehaviour
{
    AudioSource sfx;

    private Rigidbody2D rb;
    [SerializeField] AudioClip sfxBall;
    [SerializeField] AudioClip sfxGoal;

    [SerializeField] float force;
    [SerializeField] float delay;
    [SerializeField] GameManager gameManager;
    const float MIN_ANG = 25.0f;
    const float MAX_ANG = 40.0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sfx = GetComponent<AudioSource>();

        rb = GetComponent<Rigidbody2D>();
        transform.position = new Vector3(0, 0, 0);

        int directionX = Random.Range(0, 2) == 0 ? -1 : 1; // El límite superior es exclusivo (el 2 quedaría fuera).
        StartCoroutine(throwBall(directionX));
    }

    IEnumerator throwBall(int directionX)
    {
        transform.position = new Vector3(0, 0, 0); //Vector3.zero;
        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(delay);

        float angulo = Random.Range(MIN_ANG, MAX_ANG) * Mathf.Deg2Rad;
        int directionY = Random.Range(0, 2) == 0 ? -1 : 1;

        float x = Mathf.Cos(angulo) * directionX;
        float y = Mathf.Sin(angulo) * directionY;

        rb.AddForce(new Vector2(x, y) * force, ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        sfx.clip = sfxBall;
        sfx.Play();
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        Debug.Log("Gol en " + collider.tag + "!!");
        sfx.clip = sfxGoal;
        sfx.Play();
        if (collider.tag.Equals("PorteriaIzq"))
        {
            StartCoroutine(throwBall(1));
            gameManager.AddPointP2();
        }
        else if (collider.tag.Equals("PorteriaDer"))
        {
            StartCoroutine(throwBall(-1));
            gameManager.AddPointP1();
        }
    }
}