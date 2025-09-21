using UnityEngine;

public class ResetPosition : MonoBehaviour
{

    public Transform referencePoint;


    public void OnResetPos()
    {
        if (referencePoint != null)
        {
            transform.position = referencePoint.position;
            transform.rotation = referencePoint.rotation;
        }
        else
        {
            Debug.LogWarning("No transform");
        }
    }
}
