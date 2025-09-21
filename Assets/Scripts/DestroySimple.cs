using UnityEngine;

public class DestroySimple : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 10f); // destruye este objeto después de 5 segundos
    }
}
