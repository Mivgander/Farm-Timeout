using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private Item item;
    [SerializeField] private SpriteRenderer itemHolderRenderer;

    public bool SetItem(Item newItem)
    {
        if (item != null)
        {
            return false;
        }

        item = newItem;
        UpdateUI();

        return true;
    }

    public Item GetItem()
    {
        if (item == null)
        {
            return null;
        }

        return item;
    }

    public bool HasItem()
    {
        return item != null;
    }

    public void RemoveItem()
    {
        item = null;
        UpdateUI();
    }

    private void UpdateUI()
    {
        itemHolderRenderer.sprite = item?.itemPreview;
    }
}
