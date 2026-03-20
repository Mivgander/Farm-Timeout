using System.Collections.Generic;
using UnityEngine;

public class PlantObject : MonoBehaviour
{
    public PlantItem plantItem;
    public float growTime = 10f;
    public List<Sprite> growStagesSprites;
    public bool canGrow = true;

    private SpriteRenderer spriteRenderer;

    private float growingTime = 0f;
    public bool grown { get; private set; } = false;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = growStagesSprites[0];
    }

    private void Update()
    {
        if (grown || !canGrow)
        {
            return;
        }

        if (growingTime >= growTime)
        {
            spriteRenderer.sprite = growStagesSprites[growStagesSprites.Count - 1];
            grown = true;
            return;
        }

        growingTime += Time.deltaTime;
        float changeSpriteTime = growTime / (growStagesSprites.Count - 1);
        int currentSpriteIndex = (int)Mathf.Floor(growingTime / changeSpriteTime);

        spriteRenderer.sprite = growStagesSprites[currentSpriteIndex];
    }
}
