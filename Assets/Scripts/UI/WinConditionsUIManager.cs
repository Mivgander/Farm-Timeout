using System.Collections.Generic;
using UnityEngine;

public class WinConditionsUIManager : MonoBehaviour
{
    public GameObject parent;
    public GameObject elementPrefab;

    public void InitUI(Dictionary<PlantItem, int> winConditions)
    {
        foreach (KeyValuePair<PlantItem, int> keyValue in winConditions)
        {
            GameObject newElement = Instantiate(elementPrefab, parent.transform);
            newElement.GetComponent<WinConditionElementUI>().Setup(keyValue.Key, 0, keyValue.Value);
        }
    }

    public void UpdateUI(Dictionary<PlantItem, int> winConditions, Dictionary<PlantItem, int> currentState)
    {
        foreach (Transform element in parent.transform)
        {
            Destroy(element.gameObject);
        }

        foreach (KeyValuePair<PlantItem, int> keyValue in winConditions)
        {
            GameObject newElement = Instantiate(elementPrefab, parent.transform);
            int currentValue = 0;
            if (currentState.ContainsKey(keyValue.Key))
            {
                currentValue = currentState[keyValue.Key];
            }
            newElement.GetComponent<WinConditionElementUI>().Setup(keyValue.Key, currentValue, keyValue.Value);
        }
    }
}
