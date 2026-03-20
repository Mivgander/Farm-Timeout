using UnityEngine;

public class GlobalAudioSource : MonoBehaviour
{
    public static GlobalAudioSource Instance { get; private set; }
    
    public AudioSource source { get; private set; }

    private void Awake()
    {
        source = GetComponent<AudioSource>();

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
}
