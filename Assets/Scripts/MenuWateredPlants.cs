using UnityEngine;

public class MenuWateredPlants : MonoBehaviour
{
    [SerializeField] private SeedItem carrots;
    [SerializeField] private SeedItem tomatoes;

    private void Start()
    {
        foreach (Transform child in transform)
        {
            FarmTile farmTile = child.gameObject.GetComponent<FarmTile>();
            if (farmTile != null)
            {
                if (Random.Range(0, 2) > 0)
                {
                    farmTile.Plant(carrots.plantPrefab);
                }
                else
                {
                    farmTile.Plant(tomatoes.plantPrefab);
                }
            }
        }
    }
}
