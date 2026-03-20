using UnityEngine;

[CreateAssetMenu(fileName = "WaterCanItem", menuName = "Scriptable Objects/WaterCanItem")]
public class WaterCanItem : Item, IFarmTileAction, IWaterCanContainerAction
{
    public void UseFarmTile(FarmTile farmTile, PlayerInventory playerInventory)
    {
        farmTile.Water();
    }

    public void UseWaterCanContainer(PlayerInventory playerInventory)
    {
        playerInventory.RemoveItem();
    }
}
