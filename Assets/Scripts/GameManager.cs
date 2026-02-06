using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    int p1Score;
    int p2Score;
    bool running = false;
    bool finish = false;
    [SerializeField] TMP_Text txtScore;
    [SerializeField] GameObject pelota;

    void Start()
    {
        Cursor.visible = false;
    }

    public void AddPointP1()
    {
        p1Score++;
        txtScore.text = p1Score + "-" + p2Score;

        if (p1Score == 3)
        {
            finish = true;
            running = false;
            pelota.SetActive(false);
            txtScore.text = "Ganador: Jugador ROJO";
            txtScore.fontSize = 40;

            VertexGradient textGradient = txtScore.colorGradient;
            textGradient.bottomLeft = new Color32(255, 185, 0, 255);
            textGradient.bottomRight = new Color32(255, 84, 84, 255);
            textGradient.topLeft = new Color32(255, 49, 96, 255);
            textGradient.topRight = new Color32(255, 0, 0, 255);
            txtScore.colorGradient = textGradient;

            StartCoroutine(EsperarGanador());
        }
    }
    public void AddPointP2()
    {
        p2Score++;
        txtScore.text = p1Score + "-" + p2Score;

        if (p2Score == 3)
        {
            finish = true;
            running = false;
            pelota.SetActive(false);
            txtScore.text = "Ganador: Jugador AZUL";
            txtScore.fontSize = 40;

            VertexGradient textGradient = txtScore.colorGradient;
            textGradient.bottomLeft = new Color32(0, 185, 255, 255);
            textGradient.bottomRight = new Color32(0, 140, 255, 255);
            textGradient.topLeft = new Color32(0, 90, 200, 255);
            textGradient.topRight = new Color32(0, 50, 160, 255);
            txtScore.colorGradient = textGradient;
            StartCoroutine(EsperarGanador());
        }
    }

    IEnumerator EsperarGanador()
    {
        print(Time.time);
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(0);
        print(Time.time);
    }

    void Update()
    {
        if ("LoadScreen" == SceneManager.GetActiveScene().name && Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(1);
            finish = false;
        }

        if (!running && "MainScene" == SceneManager.GetActiveScene().name && !finish)
        {
            txtScore.text = "0-0";
            txtScore.fontSize = 70;
            p1Score = 0;
            p2Score = 0;
            pelota.SetActive(true);
            running = true;

            VertexGradient textGradient = txtScore.colorGradient;

            textGradient.topLeft = new Color32(255, 0, 0, 255);
            textGradient.bottomLeft = new Color32(255, 0, 0, 255);
            textGradient.topRight = new Color32(0, 0, 255, 255);
            textGradient.bottomRight = new Color32(0, 0, 255, 255);

            txtScore.colorGradient = textGradient;
        }
    }
}
