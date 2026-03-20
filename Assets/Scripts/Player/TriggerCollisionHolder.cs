using UnityEngine;

public class TriggerCollisionHolder : MonoBehaviour
{
    public GameObject recentTriggerGameObject {  get; private set; }

    private void OnDisable()
    {
        recentTriggerGameObject = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        recentTriggerGameObject = collision.gameObject;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        recentTriggerGameObject = null;
    }
}
