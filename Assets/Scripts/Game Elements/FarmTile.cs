using UnityEngine;

public class FarmTile : MonoBehaviour
{
    public bool isWatered = false;
    public float timeToDry = 20f;
    public GameObject dryIndicator;
    public RuleTile wateredTile;
    public RuleTile dryTile;

    [Header("Sounds")]
    [SerializeField] private AudioClip plantClip;
    [SerializeField] private AudioClip waterClip;

    private AudioSource audioSource;

    
    private Vector3Int myPosition;
    private float currentTimeToDry = 0f;
    private GameObject currentPlant;
    private PlantObject currentPlantObject;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void SetPosition(Vector3Int pos)
    {
        myPosition = pos;
    }

    public void Plant(GameObject plantPrefab)
    {
        PlantObject plantObject = plantPrefab.GetComponent<PlantObject>();

        if (plantObject == null)
        {
            return;
        }

        currentPlant = Instantiate(plantPrefab, transform.position, Quaternion.identity, transform);
        currentPlantObject = currentPlant.GetComponent<PlantObject>();
        if (!isWatered)
        {
            Dry();
        }

        if (plantClip != null)
        {
            audioSource.PlayOneShot(plantClip);
        }
    }

    private void Update()
    {
        if (currentTimeToDry < timeToDry)
        {
            currentTimeToDry += Time.deltaTime;
        }
        else if (isWatered)
        {
            Dry();
        }
    }

    public void Water()
    {
        isWatered = true;
        currentTimeToDry = 0;
        dryIndicator.SetActive(false);

        GroundManager.Instance.SetFarmTile(myPosition, wateredTile);

        if (waterClip != null)
        {
            audioSource.PlayOneShot(waterClip);
        }

        if (!IsEmpty())
        {
            currentPlantObject.canGrow = true;
        }
    }

    public void Dry()
    {
        isWatered = false;

        if (!IsEmpty() && currentPlantObject.canGrow)
        {
            currentPlantObject.canGrow = false;
        }

        GroundManager.Instance.SetFarmTile(myPosition, dryTile);

        dryIndicator.SetActive(true);
    }

    public void Harvest(PlayerInventory inventory)
    {
        if (IsEmpty() || !currentPlantObject.grown)
        {
            return;
        }

        Destroy(currentPlant);

        inventory.SetItem(currentPlantObject.plantItem);

        if (currentPlantObject.plantItem.harvestClip != null)
        {
            audioSource.PlayOneShot(currentPlantObject.plantItem.harvestClip);
        }

        currentPlant = null;
        currentPlantObject = null;
    }

    public bool IsEmpty()
    {
        return currentPlant == null;
    }
}
