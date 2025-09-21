using UnityEngine;

public class FirstMaterial : MonoBehaviour
{
    public static FirstMaterial Instance { get; private set; }

    [SerializeField] private MaterialType.MaterialEnum primerMaterial = MaterialType.MaterialEnum.None;
    [SerializeField] private MaterialType.MaterialEnum segundoMaterial = MaterialType.MaterialEnum.None;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AgregarMaterial(MaterialType.MaterialEnum value)
    {
        if (primerMaterial == MaterialType.MaterialEnum.None)
        {
            primerMaterial = value;
            Debug.Log("Primer material asignado: " + primerMaterial);
            return;
        }

        if (segundoMaterial == MaterialType.MaterialEnum.None)
        {
            segundoMaterial = value;
            Debug.Log("Segundo material asignado: " + segundoMaterial);
            return;
        }

        segundoMaterial = value;
        Debug.Log("Segundo material reemplazado: " + segundoMaterial);
    }

    public void QuitarMaterial(MaterialType.MaterialEnum value)
    {
        if (segundoMaterial == value)
        {
            segundoMaterial = MaterialType.MaterialEnum.None;
            Debug.Log("Se quitó el segundo material.");
            return;
        }

        if (primerMaterial == value)
        {
            primerMaterial = segundoMaterial;
            segundoMaterial = MaterialType.MaterialEnum.None;
            Debug.Log("Se quitó el primer material, el segundo pasó a ser el primero.");
        }
    }

    public void AgregarCobre() => AgregarMaterial(MaterialType.MaterialEnum.Cobre);
    public void AgregarPlata() => AgregarMaterial(MaterialType.MaterialEnum.Plata);
    public void AgregarOro() => AgregarMaterial(MaterialType.MaterialEnum.Oro);
    public void AgregarZinc() => AgregarMaterial(MaterialType.MaterialEnum.Zinc);
    public void AgregarPlomo() => AgregarMaterial(MaterialType.MaterialEnum.Plomo);

    public void QuitarCobre() => QuitarMaterial(MaterialType.MaterialEnum.Cobre);
    public void QuitarPlata() => QuitarMaterial(MaterialType.MaterialEnum.Plata);
    public void QuitarOro() => QuitarMaterial(MaterialType.MaterialEnum.Oro);
    public void QuitarZinc() => QuitarMaterial(MaterialType.MaterialEnum.Zinc);
    public void QuitarPlomo() => QuitarMaterial(MaterialType.MaterialEnum.Plomo);

    public void ResetMaterials()
    {
        primerMaterial = MaterialType.MaterialEnum.None;
        segundoMaterial = MaterialType.MaterialEnum.None;
        Debug.Log("Se reiniciaron los materiales en FirstMaterial.");
    }

    public MaterialType.MaterialEnum GetPrimerMaterial() => primerMaterial;
    public MaterialType.MaterialEnum GetSegundoMaterial() => segundoMaterial;
}
