using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [System.Serializable] public class CombinationCkeck
    {
        [System.Serializable] public class CombinationDTO
        {
            public string nameCombination;
            public GameObject imageCkeck;
        }
        public List<CombinationDTO> combinationsList = new List<CombinationDTO>();
    }
    public static UIManager Instance { get; private set; }
    public CombinationCkeck combinations;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // evita duplicados
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void CkeckCombination(string value)
    {
        foreach (var combo in combinations.combinationsList)
        {
            if (combo.imageCkeck != null)
            {
                bool isMatch = combo.nameCombination == value;
                combo.imageCkeck.SetActive(isMatch);

                if (isMatch)
                    Debug.Log($"✔ Combinación correcta: {combo.nameCombination}");
            }
        }
    }

}

