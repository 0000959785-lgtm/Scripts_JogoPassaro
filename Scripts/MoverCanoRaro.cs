using UnityEngine;

public class MoverCanoRaro : MonoBehaviour
{
    public float velocidadeHorizontal = 3f;
    public float velocidadeVertical = 2f;

    private int direcao = 1;

    void Update()
    {
        if (transform.position.y >= 14f)
        {
            direcao = -1;
        }
        else if (transform.position.y <= 8f)
        {
            direcao = 1;
        }

        if (transform.position.x < -15)
        {
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        transform.Translate(
            Vector3.left * velocidadeHorizontal * Time.fixedDeltaTime +
            Vector3.up * direcao * velocidadeVertical * Time.fixedDeltaTime
        );
    }
}