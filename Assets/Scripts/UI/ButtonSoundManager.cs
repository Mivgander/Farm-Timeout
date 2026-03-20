using UnityEngine;
using UnityEngine.UI;

public class ButtonSoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip buttonClickClip;
    private Button myButton;

    private void Awake()
    {
        myButton = GetComponent<Button>();
    }

    private void Start()
    {
        myButton.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        if (GlobalAudioSource.Instance != null)
        {
            GlobalAudioSource.Instance.source.PlayOneShot(buttonClickClip);
        }
    }
}
