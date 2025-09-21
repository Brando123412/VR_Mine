using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class FusionRule
{
    public MaterialType.MaterialEnum materialA;
    public MaterialType.MaterialEnum materialB;
    public string fusionName;
    public GameObject fusionResultPrefab;
}

public class FusionResultData
{
    public string Name;
    public GameObject Prefab;
}

public class CollisionParticleController : MonoBehaviour
{
    public ParticleSystem collisionParticles;
    public List<FusionRule> fusionRules;

    private float collisionTimer = 0f;
    private bool isFused = false;
    private Vector3 lastMidpoint;

    [SerializeField] Transform puntoPivot;
    [SerializeField] private GameObject prefabPlataEsterlina;
    [SerializeField] private GameObject prefabConductores;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Sphere") && other.gameObject != gameObject)
        {
            Vector3 midpoint = (transform.position + other.transform.position) / 2f;
            lastMidpoint = midpoint;

            if (!isFused)
            {
                collisionParticles.transform.position = midpoint;
                if (!collisionParticles.gameObject.activeSelf)
                    collisionParticles.gameObject.SetActive(true);
            }
            else
            {
                collisionParticles.gameObject.SetActive(false);
            }

            collisionTimer += Time.deltaTime;

            if (collisionTimer >= 2f && !isFused)
            {
                var matA = FirstMaterial.Instance.GetPrimerMaterial();
                var matB = FirstMaterial.Instance.GetSegundoMaterial();

                if (matA != MaterialType.MaterialEnum.None && matB != MaterialType.MaterialEnum.None)
                {
                    if (GetInstanceID() < other.GetInstanceID())
                    {
                        FusionResultData fusionResult = CheckFusion(matA, matB);

                        if (fusionResult != null)
                        {
                            Debug.Log($"Fusion exitosa: {matA} + {matB} = {fusionResult.Name}");

                            if (fusionResult.Prefab != null)
                            {
                                Instantiate(fusionResult.Prefab, puntoPivot.position, puntoPivot.rotation);
                                UIManager.Instance.CkeckCombination(fusionResult.Name);
                            }
                            else
                            {
                                Debug.LogWarning($"La regla de fusion '{fusionResult.Name}' no tiene un prefab asignado.");
                            }

                            isFused = true;
                            FirstMaterial.Instance.ResetMaterials();
                        }
                        else
                        {
                            Debug.Log($"No se encontro una regla de fusion para: {matA} + {matB}");
                            FirstMaterial.Instance.ResetMaterials();
                        }
                    }
                }

                collisionParticles.gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Sphere") && other.gameObject != gameObject)
        {
            collisionParticles.gameObject.SetActive(false);
            collisionTimer = 0f;
            isFused = false;
        }
    }

    private FusionResultData CheckFusion(MaterialType.MaterialEnum a, MaterialType.MaterialEnum b)
    {
        if (a == MaterialType.MaterialEnum.Plata && b == MaterialType.MaterialEnum.Cobre)
        {
            return new FusionResultData
            {
                Name = "PlataEsterlina",
                Prefab = prefabPlataEsterlina,
            };
        }
        else if (a == MaterialType.MaterialEnum.Cobre && b == MaterialType.MaterialEnum.Plata)
        {
            return new FusionResultData
            {
                Name = "Conductores",
                Prefab = prefabConductores
            };
        }

        if (a > b)
        {
            var temp = a;
            a = b;
            b = temp;
        }

        foreach (var rule in fusionRules)
        {
            var ruleA = rule.materialA;
            var ruleB = rule.materialB;

            if (ruleA > ruleB)
            {
                var temp = ruleA;
                ruleA = ruleB;
                ruleB = temp;
            }

            if (a == ruleA && b == ruleB)
            {
                return new FusionResultData
                {
                    Name = rule.fusionName,
                    Prefab = rule.fusionResultPrefab
                };
            }
        }

        return null;
    }
}
