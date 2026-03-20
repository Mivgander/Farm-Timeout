using UnityEngine;

[CreateAssetMenu(fileName = "Seed", menuName = "Scriptable Objects/Seed")]
public class SeedItem : Item, IFarmTileAction
{
    public GameObject plantPrefab;

    public void UseFarmTile(FarmTile farmTile, PlayerInventory playerInventory)
    {
        if (!farmTile.IsEmpty())
        {
            return;
        }

        farmTile.Plant(plantPrefab);
        playerInventory.RemoveItem();
    }
}
