using System.Collections.Generic;
using UnityEngine;

public class OrbitController : MonoBehaviour
{
    [Header("Objeto que rota y sube/baja")]
    public Transform objeto;

    [Header("Rotación")]
    public float velocidadRotacion = 100f; // grados por segundo

    [Header("Movimiento de flotación")]
    public float amplitud = 0.5f; // cuánto sube y baja
    public float frecuencia = 2f; // velocidad del movimiento

    private Vector3 posicionInicial;

    void Start()
    {
        if (objeto != null)
            posicionInicial = objeto.position;
    }

    void Update()
    {
        if (objeto != null)
        {
            // Rotación sobre su eje Y
            objeto.Rotate(Vector3.up * velocidadRotacion * Time.deltaTime, Space.Self);

            // Movimiento vertical de subida y bajada
            float nuevaY = posicionInicial.y + Mathf.Sin(Time.time * frecuencia) * amplitud;
            objeto.position = new Vector3(objeto.position.x, nuevaY, objeto.position.z);
        }
    }
}
