using UnityEngine;

public class GeradorObstaculos : MonoBehaviour
{
    [Header("Referências")]
    public GameObject prefabVerde;
    public GameObject prefabVermelho;
    private GameObject prefabEscolhido;
    public moverPassaro player;

    [Header("Configurações de Tempo")]
    [Tooltip("Tempo em segundos entre o surgimento de cada cano")]
    public float tempoMaximo = 2f;
    private float cronometro = 0f;

    [Header("Configurações de Altura")]
    [Tooltip("O quanto o cano pode subir ou descer a partir da posição do Gerador")]
    public float alturaMin = -1f;
    public float alturaMax = 3f;

    void Update()
    {
        if (prefabVerde && prefabVermelho != null)
        {
            cronometro += Time.deltaTime;

            if (cronometro > tempoMaximo)
            {
                Spawn();
                cronometro = 0f; // Reseta o temporizador
            }
        }
    }

    public void Spawn()
    {
        float altura = Random.Range(alturaMin, alturaMax);

        Vector3 posicaoSpawn = new Vector3(
            transform.position.x,
            altura,
            transform.position.z
        );

        if (player.pontos < 10)
        {
            prefabEscolhido = prefabVerde;
        }
        else
        {
            prefabEscolhido = prefabVermelho;
        }

        Instantiate(prefabEscolhido, posicaoSpawn, Quaternion.identity);
    }
}