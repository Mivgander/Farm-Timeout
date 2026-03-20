using UnityEngine;

[CreateAssetMenu(fileName = "Plant", menuName = "Scriptable Objects/Plant")]
public class PlantItem : Item, IPlantContainerAction
{
    public PlantType type;
    public AudioClip harvestClip;

    public void UsePlantContainer(PlantContainer plantContainer, PlayerInventory playerInventory)
    {
        Item currentItem = playerInventory.GetItem();

        if (currentItem == null)
        {
            return;
        }

        PlantItem plantItem = currentItem as PlantItem;

        if (plantItem == null)
        {
            return;
        }

        plantContainer.StorePlant(plantItem);
        playerInventory.RemoveItem();
    }
}
