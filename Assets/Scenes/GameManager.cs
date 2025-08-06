using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject ballPrefab;
    public int ballCount = 5;
    public float spawnArea = 20f;

    public Text scoreText;
    private int score = 0;

    void Awake()
    {
        // instance = this;
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

    }

    void Start()
    {
        SpawnBalls();
        UpdateScoreText();
    }

    void SpawnBalls()
    {
        for (int i = 0; i < ballCount; i++)
        {
            Vector3 spawnPosition = new Vector3(
                Random.Range(-spawnArea, spawnArea),
                0.5f,
                Random.Range(-spawnArea, spawnArea)
            );
            Instantiate(ballPrefab, spawnPosition, Quaternion.identity);
        }
    }

    public void CollectBall()
    {
        score++;
        UpdateScoreText();
        SpawnNewBall();
    }

    void SpawnNewBall()
    {
        Vector3 spawnPosition = new Vector3(
            Random.Range(-spawnArea, spawnArea),
            0.5f,
            Random.Range(-spawnArea, spawnArea)
        );
        Instantiate(ballPrefab, spawnPosition, Quaternion.identity);
    }

    void UpdateScoreText()
    {
            if (scoreText != null)
            {
                scoreText.text = "Score: " + score.ToString();
            }
            else
            {
                Debug.LogError("ScoreText reference is missing in GameManager!");
            }
        }
}
