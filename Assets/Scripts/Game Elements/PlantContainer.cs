using UnityEngine;

public class PlantContainer : MonoBehaviour
{
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void StorePlant(PlantItem newPlant)
    {
        LevelManager.Instance.StorePlant(newPlant);
        audioSource.Play();
    }
}
