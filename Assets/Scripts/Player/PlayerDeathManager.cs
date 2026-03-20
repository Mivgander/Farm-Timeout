using System.Collections;
using UnityEngine;

public class PlayerDeathManager : MonoBehaviour
{
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Transform playerDeathPoint;
    [SerializeField] private float deathTimeSeconds;

    [Header("UI")]
    [SerializeField] private GameObject timerParent;
    [SerializeField] private TimerController timer;

    private void Start()
    {
        timerParent.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerInventory playerInventory = collision.GetComponent<PlayerInventory>();
        if (playerInventory == null)
        {
            return;
        }

        StartCoroutine(DeathSequence(playerInventory));
    }

    private IEnumerator DeathSequence(PlayerInventory playerInventory)
    {
        playerInventory.transform.position = playerDeathPoint.position;
        playerInventory.RemoveItem();
        timer.StartCountdown(deathTimeSeconds);
        timerParent.SetActive(true);

        yield return new WaitForSeconds(deathTimeSeconds);

        timerParent.SetActive(false);
        playerInventory.transform.position = playerSpawnPoint.position;
    }
}
