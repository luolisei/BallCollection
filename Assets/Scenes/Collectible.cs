using UnityEngine;

public class Collectible : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.CollectBall();
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("GameManager instance is missing!");
            }
        }
    }
}