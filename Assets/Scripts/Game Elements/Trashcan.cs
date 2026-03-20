using UnityEngine;

public class Trashcan : MonoBehaviour
{
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayClip()
    {
        audioSource.Play();
    }
}
