using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class moverPassaro : MonoBehaviour
{
    [Header("Configurações do Player")]
    public float forcaPulo = 5.0f;

    Rigidbody rb;

    [Header("Pontos")]
    public int pontos = 0;
    public TextMeshProUGUI textoPontos;
    public int recorde = 0;
    public TextMeshProUGUI textoRecorde;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        recorde = PlayerPrefs.GetInt("Recorde", 0);

        if (recorde < 10)
        {
            textoRecorde.text = "Recorde: 0" + recorde;
        }
        else
        {
            textoRecorde.text = "Recorde: " + recorde;
        }

        textoPontos.text = "00";
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonUp(0)) 
        {
           rb.linearVelocity = Vector3.up * forcaPulo;
        }

        if (transform.position.y > 11) 
        {
            Time.timeScale = 1f; // Garante que o tempo volte ao normal
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void VerificarRecorde() 
    {
        if (pontos > recorde)
        {
            recorde = pontos;
            PlayerPrefs.SetInt("Recorde", recorde); // o PlayerPrefs.SetInt() ira salvar esta informação no computador, a difenrença entre ele e o texto.text é que o texto muda ali na hora e nao armazena, ja o PlayerPerfs salva
            PlayerPrefs.Save();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("aumentarPontos"))
        {
            pontos++;

            if (pontos < 10)
            {
                textoPontos.text = "0" + pontos;
            }
            else
            {
                textoPontos.text = "" + pontos;
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("canos")) 
        {
            Time.timeScale = 1f; // Garante que o tempo volte ao normal
            VerificarRecorde();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
