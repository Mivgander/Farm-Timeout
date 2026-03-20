using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Transform tileHitbox;
    [SerializeField] private Vector2 hitboxOffset;
    [SerializeField] private GameObject spriteHolder;

    private PlayerInputActions inputActions;
    private PlayerMovement playerMovement;
    private PlayerInventory playerInventory;

    private bool canInteract = true;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        playerMovement = GetComponent<PlayerMovement>();
        playerInventory = GetComponent<PlayerInventory>();

        spriteHolder.SetActive(false);
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Interact.performed += UseItem;
    }

    private void OnDisable()
    {
        inputActions.Player.Interact.performed -= UseItem;
        inputActions.Disable();
    }

    private void Start()
    {
        LevelManager.Instance.OnLevelComplete += OnLevelEnd_EventHandler;
        LevelManager.Instance.OnGameOver += OnLevelEnd_EventHandler;
    }

    private void Update()
    {
        if (playerMovement.isMoving)
        {
            spriteHolder.SetActive(false);
            Vector2 playerMove = playerMovement.movement;
            if (playerMove.x != 0 && playerMove.y != 0)
            {
                playerMove = new Vector2(Mathf.Round(playerMove.x), 0);
            }

            float xOffset = 0.2f;
            if (playerMove.x > 0)
            {
                xOffset *= -1;
            }

            tileHitbox.localPosition = hitboxOffset + playerMove + new Vector2(xOffset, 0);
        }
        else
        {
            Vector3Int tileIndex = new Vector3Int(Mathf.FloorToInt(tileHitbox.position.x), Mathf.FloorToInt(tileHitbox.position.y), 0);
            spriteHolder.transform.position = GroundManager.Instance.TileToWorld(tileIndex);
            spriteHolder.SetActive(true);
        }
    }

    private void UseItem(InputAction.CallbackContext context)
    {
        if (playerMovement.isMoving || !canInteract)
        {
            return;
        }

        bool result = TryUseTile();

        if (result)
        {
            return;
        }

        TryUseGameObject();
    }

    private bool TryUseTile()
    {

        Vector3Int tileIndex = new Vector3Int(Mathf.FloorToInt(tileHitbox.position.x), Mathf.FloorToInt(tileHitbox.position.y), 0);
        
        FarmTile farmTile = GroundManager.Instance.GetFarmTile(tileIndex);

        bool result = UseFarmTile(farmTile);

        if (result)
        {
            return true;
        }

        return false;
    }

    private bool TryUseGameObject()
    {
        TriggerCollisionHolder triggerCollisionHolder = spriteHolder.GetComponent<TriggerCollisionHolder>();

        if (triggerCollisionHolder == null)
        {
            return false;
        }

        if (triggerCollisionHolder.recentTriggerGameObject == null)
        {
            return false;
        }

        SeedContainer seedContainer = triggerCollisionHolder.recentTriggerGameObject.GetComponent<SeedContainer>();

        bool result = UseSeedContainer(seedContainer);

        if (result)
        {
            return true;
        }

        PlantContainer plantContainer = triggerCollisionHolder.recentTriggerGameObject.GetComponent<PlantContainer>();

        result = UsePlantContainer(plantContainer);

        if (result)
        {
            return true;
        }

        Trashcan trashcan = triggerCollisionHolder.recentTriggerGameObject.GetComponent<Trashcan>();

        result = UseTrashcan(trashcan);

        if (result)
        {
            return true;
        }

        WaterCanContainer waterCanContainer = triggerCollisionHolder.recentTriggerGameObject.GetComponent<WaterCanContainer>();

        result = UseWaterCanContainer(waterCanContainer);

        if (result)
        {
            return true;
        }

        return false;
    }

    private bool UseSeedContainer(SeedContainer seedContainer)
    {
        if (seedContainer == null)
        {
            return false;
        }

        Item currentItem = playerInventory.GetItem();

        if (currentItem != null)
        {
            return false;
        }

        playerInventory.SetItem(seedContainer.GetSeed());

        return true;
    }

    private bool UsePlantContainer(PlantContainer plantContainer)
    {
        if (plantContainer == null)
        {
            return false;
        }

        Item currentItem = playerInventory.GetItem();

        if (currentItem == null)
        {
            return false;
        }

        IPlantContainerAction action = currentItem as IPlantContainerAction;

        if (action == null)
        {
            return false;
        }

        action.UsePlantContainer(plantContainer, playerInventory);

        return true;
    }

    private bool UseWaterCanContainer(WaterCanContainer waterCanContainer)
    {
        if (waterCanContainer == null)
        {
            return false;
        }

        Item currentItem = playerInventory.GetItem();

        if (currentItem == null)
        {
            waterCanContainer.SetWateringCan(playerInventory);

            return true;
        }

        IWaterCanContainerAction action = currentItem as IWaterCanContainerAction;

        if (action == null)
        {
            return false;
        }

        action.UseWaterCanContainer(playerInventory);

        return true;
    }

    private bool UseTrashcan(Trashcan trashcan)
    {
        if (trashcan == null)
        {
            return false;
        }

        Item currentItem = playerInventory.GetItem();

        if (currentItem == null)
        {
            return false;
        }

        currentItem.UseTrashcan(playerInventory, trashcan);

        return true;
    }

    private bool UseFarmTile(FarmTile farmTile)
    {
        if (farmTile == null)
        {
            return false;
        }

        Item currentItem = playerInventory.GetItem();

        if (currentItem == null)
        {
            farmTile.Harvest(playerInventory);
            return true;
        }

        IFarmTileAction action = currentItem as IFarmTileAction;

        if (action == null)
        {
            return false;
        }

        action.UseFarmTile(farmTile, playerInventory);

        return true;
    }

    private void OnLevelEnd_EventHandler(object sender, EventArgs e)
    {
        canInteract = false;
    }
}
