using UnityEngine;

public class MenuInicial : MonoBehaviour
{
    public GameObject menuInicial;
    public GameObject interfaceJogo;

    void Start()
    {
        Time.timeScale = 0f;

        menuInicial.SetActive(true);
        interfaceJogo.SetActive(false);
    }

    public void Jogar()
    {
        Time.timeScale = 1f;

        menuInicial.SetActive(false);
        interfaceJogo.SetActive(true);
    }
}