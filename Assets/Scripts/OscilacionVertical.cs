using UnityEngine;

public class OscilacionVertical : MonoBehaviour
{
    [Header("Parámetros de Oscilación")]
    public float amplitud = 1f;       // qué tan alto/bajo se mueve
    public float velocidad = 2f;      // qué tan rápido oscila
    public float desplazamiento = 0f; // para variar la fase

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        float nuevaY = posicionInicial.y + Mathf.Sin(Time.time * velocidad + desplazamiento) * amplitud;
        transform.position = new Vector3(posicionInicial.x, nuevaY, posicionInicial.z);
    }
}
