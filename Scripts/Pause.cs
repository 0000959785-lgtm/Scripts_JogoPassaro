using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    public GameObject menu; // cria um gameObjec public que sera para colocar um gameObject la no inspector

    public void AbrirMenu() // função para abrir o menu
    { 
        menu.SetActive(true);    // vai ativar o menu, pense o Set Active como Faça que a tela esteja True(aparecendo) ou False (Apagada)
        Time.timeScale = 0f; // seta a velocidade do jogo como 0(ficara congelado)
    }

    public void FecharMenu() // void para fechar o menu
    {
        menu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ResetarJogo() 
    {
        Time.timeScale = 1f; // Garante que o tempo volte ao normal
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
