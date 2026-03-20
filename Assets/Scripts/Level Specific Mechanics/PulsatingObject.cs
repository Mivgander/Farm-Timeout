using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PulsatingObject : MonoBehaviour
{
    [Header("Base Settings")]
    [SerializeField] private float timeBeetweenStateChange = 10f;
    [SerializeField] private bool enableAtStart = true;

    [Header("Color Pulse")]
    [SerializeField] private Color firstColor;
    [SerializeField] private Color secondColor;
    public float speed = 2f;
    public float timeBeforeStateChange = 3f;

    [Header("Events")]
    public UnityEvent enableEvent;
    public UnityEvent disableEvent;

    private SpriteRenderer spriteRenderer;
    private bool canPulsate = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        spriteRenderer.color = firstColor;

        if (enableAtStart)
        {
            Enable();
        }
        else
        {
            Disable();
        }

        StartCoroutine(ChangeState());
    }

    private void Update()
    {
        if (!canPulsate)
        {
            return;
        }

        float t = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        spriteRenderer.color = Color.Lerp(firstColor, secondColor, t);
    }

    private IEnumerator ChangeState()
    {
        yield return new WaitForSeconds(timeBeetweenStateChange - timeBeforeStateChange);

        if (spriteRenderer.enabled)
        {
            canPulsate = true;
        }

        yield return new WaitForSeconds(timeBeforeStateChange);

        canPulsate = false;
        spriteRenderer.color = firstColor;

        if (spriteRenderer.enabled)
        {
            Disable();
        }
        else
        {
            Enable();
        }

        StartCoroutine(ChangeState());
    }

    private void Enable()
    {
        spriteRenderer.enabled = true;
        enableEvent?.Invoke();
    }

    private void Disable()
    {
        spriteRenderer.enabled = false;
        disableEvent?.Invoke();
    }
}
