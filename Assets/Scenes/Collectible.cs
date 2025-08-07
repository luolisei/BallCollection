using UnityEngine;

public class Collectible : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (MyGameManager.instance != null)
            {
                MyGameManager.instance.CollectBall();
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("MyGameManager instance is missing!");
            }
        }
    }
}