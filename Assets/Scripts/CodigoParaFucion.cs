using UnityEngine;

public class CodigoParaFucion : MonoBehaviour
{
    [SerializeField] GameObject obj;
    [SerializeField] GameObject flecha;
    private Camera camara;
    void Start()
    {
        camara = Camera.main;
    }

    void LateUpdate()
    {
        if (camara != null)
        {
            transform.LookAt(camara.transform);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "MaterialPuro")
        {
            obj.SetActive(true);
            flecha.SetActive(false);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "MaterialPuro")
        {
            obj.SetActive(false);
            flecha.SetActive(true);
        }
    }
}
