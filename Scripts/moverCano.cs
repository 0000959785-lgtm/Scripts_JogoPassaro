using UnityEngine;
using TMPro;

public class moverCano : MonoBehaviour
{

    public float velocidade = 3f;

    void FixedUpdate()
    {
        transform.Translate(Vector3.left * velocidade * Time.fixedDeltaTime);
    }

    void Update()
    {
       
        if (transform.position.x < -15)
        {
            Destroy(gameObject);
        }

    }

}
