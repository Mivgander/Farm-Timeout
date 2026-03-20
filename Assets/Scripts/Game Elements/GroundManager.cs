using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GroundManager : MonoBehaviour
{
    [System.Serializable]
    public struct SeedContainerInitData
    {
        public Vector2 coords;
        public SeedItem seed;
    }

    public static GroundManager Instance { get; private set; }

    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap tilemap;

    [Header("Ground")]
    public RuleTile groundTile;
    public int height = 10;
    public int width = 10;

    [Header("Farm Tile")]
    public RuleTile farmTile;
    public GameObject farmTilePrefab;
    public List<Vector2Int> farmTileCoords;

    private Dictionary<Vector3Int, FarmTile> farmTiles = new Dictionary<Vector3Int, FarmTile>();

    [Header("Seed Containers")]
    public GameObject seedContainerPrefab;
    public List<SeedContainerInitData> seedContainerInitDatas;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        InitGround();
        InitFarmTiles();
        InitPlantContainers();
    }

    private void InitGround()
    {
        for (int i = -height; i < height; i++)
        {
            for (int j = -width; j < width; j++)
            {
                tilemap.SetTile(new Vector3Int(i, j, 0), groundTile);
            }
        }
    }

    private void InitFarmTiles()
    {
        foreach (Vector2Int pos in farmTileCoords)
        {
            tilemap.SetTile((Vector3Int)pos, farmTile);
            Vector3 farmTilePos = new Vector3(pos.x + 0.5f, pos.y + 0.5f, 0);
            GameObject newFarmTileObject = Instantiate(farmTilePrefab, farmTilePos, Quaternion.identity);
            FarmTile newFarmTile = newFarmTileObject.GetComponent<FarmTile>();
            newFarmTile.SetPosition((Vector3Int)pos);
            farmTiles.Add((Vector3Int)pos, newFarmTile);
        }
    }

    private void InitPlantContainers()
    {
        foreach (SeedContainerInitData seedContainerInitData in seedContainerInitDatas)
        {
            GameObject newPlantContainer = Instantiate(seedContainerPrefab, seedContainerInitData.coords, Quaternion.identity);
            newPlantContainer.GetComponent<SeedContainer>().SetSeed(seedContainerInitData.seed);
        }
    }

    public RuleTile GetTile(Vector3Int tileIndex)
    {
        return tilemap.GetTile<RuleTile>(tileIndex);
    }

    public FarmTile GetFarmTile(Vector3Int tileIndex)
    {
        if (!farmTiles.ContainsKey(tileIndex))
        {
            return null;
        }

        return farmTiles[tileIndex];
    }

    public bool SetFarmTile(Vector3Int tileIndex, RuleTile newTile)
    {
        if (!farmTiles.ContainsKey(tileIndex))
        {
            return false;
        }

        tilemap.SetTile(tileIndex, newTile);

        return true;
    }

    public Vector3 TileToWorld(Vector3Int tileIndex)
    {
        return grid.GetCellCenterWorld(tileIndex);
    }
}
