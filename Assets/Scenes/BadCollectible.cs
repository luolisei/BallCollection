using UnityEngine;

public class BadCollectible : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.PenaltyBall(); // 调用减分方法
                Destroy(gameObject);
            }
        }
    }
}