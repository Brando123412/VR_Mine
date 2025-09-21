using UnityEngine;

public class MaterialType : MonoBehaviour
{
    public enum MaterialEnum
    {
        Cobre,
        Oro,
        Plata,
        Plomo,
        Zinc,
        None
    }

    public MaterialEnum material;
}
