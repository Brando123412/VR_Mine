using UnityEngine;
using System.Collections;

public class SphereProximityDetector : MonoBehaviour
{
    public Transform collisionPointA;
    public Transform collisionPointB; 
    public GameObject sphereA;
    public GameObject sphereB;
    public ParticleSystem collisionParticles;

    public float collisionDistance = 0.1f;

    private bool isColliding = false;
    private Coroutine collisionCoroutine;

    void Update()
    {
        float dist = Vector3.Distance(collisionPointA.position, collisionPointB.position);

        if (dist < collisionDistance)
        {
            if (!isColliding)
            {
                Debug.Log("[Proximity] Colisión detectada entre esferas");
                isColliding = true;

                collisionParticles.transform.position = GetMidPoint();
                collisionParticles.Play();

                if (collisionCoroutine == null)
                {
                    collisionCoroutine = StartCoroutine(CollisionTimer());
                }
            }
            else
            {
                collisionParticles.transform.position = GetMidPoint();
            }
        }
        else
        {
            if (isColliding)
            {
                Debug.Log("[Proximity] Colisión terminada");
                isColliding = false;
                collisionParticles.Stop();

                if (collisionCoroutine != null)
                {
                    StopCoroutine(collisionCoroutine);
                    collisionCoroutine = null;
                }
            }
        }
    }

    private IEnumerator CollisionTimer()
    {
        Debug.Log("[Proximity] Esperando 3 segundos...");
        yield return new WaitForSeconds(3f);

        if (isColliding)
        {
            Debug.Log("[Proximity] Tiempo cumplido. Desactivando esferas.");
            sphereA.SetActive(false);
            sphereB.SetActive(false);
            collisionParticles.Stop();
        }

        collisionCoroutine = null;
    }

    private Vector3 GetMidPoint()
    {
        return (collisionPointA.position + collisionPointB.position) / 2f;
    }
}