using UnityEngine;

public class WaterCanContainer : MonoBehaviour
{
    [SerializeField] private WaterCanItem waterCan;

    public void SetWateringCan(PlayerInventory playerInventory)
    {
        playerInventory.SetItem(waterCan);
    }
}
