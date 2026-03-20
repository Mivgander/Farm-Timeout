using UnityEngine;

public class SeedContainer : MonoBehaviour
{
    public SpriteRenderer seedSpriteRenderer;

    private SeedItem seedItem;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateUI();
    }

    public void SetSeed(SeedItem newSeed)
    {
        seedItem = newSeed;
        UpdateUI();
    }

    public SeedItem GetSeed()
    {
        audioSource.Play();
        return seedItem;
    }

    private void UpdateUI()
    {
        seedSpriteRenderer.sprite = seedItem?.itemPreview;
    }
}
