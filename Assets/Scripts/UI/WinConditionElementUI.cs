using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinConditionElementUI : MonoBehaviour
{
    public Image itemImage;
    public TMP_Text text;

    public void Setup(PlantItem plantItem, int currentNumber, int targetNumber)
    {
        itemImage.sprite = plantItem.itemPreview;
        text.text = $"{currentNumber} / {targetNumber}";
    }
}
