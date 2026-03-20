using UnityEngine;

public abstract class Item : ScriptableObject, ITrashcanAction
{
    public string itemName;
    public Sprite itemPreview;

    public void UseTrashcan(PlayerInventory playerInventory, Trashcan trashcan)
    {
        playerInventory.RemoveItem();
        trashcan.PlayClip();
    }
}
