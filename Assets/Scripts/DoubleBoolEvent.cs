using UnityEngine;
using UnityEngine.Events;

public class DoubleBoolEvent : MonoBehaviour
{
    [Header("Condiciones")]
    [SerializeField] bool condicionA = false;
    [SerializeField] bool condicionB = false;

    [Header("Evento a ejecutar si ambas condiciones son verdaderas")]
    public UnityEvent onBothTrue;

    private bool eventoEjecutado = false; // Para que no se repita constantemente

    void Update()
    {
        if (condicionA && condicionB && !eventoEjecutado)
        {
            eventoEjecutado = true;
            onBothTrue.Invoke(); // Ejecuta todos los eventos asignados en el Inspector
        }
    }

    // Método opcional para reiniciar la condición (si quieres volver a usarlo)
    public void ResetEvento()
    {
        eventoEjecutado = false;
    }
    public void CanA(bool s)
    {
        condicionA = s;
    }
    public void CanB(bool s)
    {
        condicionB = s;
    }

}
