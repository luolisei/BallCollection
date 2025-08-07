using UnityEngine;
using UnityEngine.UI;

public class MyGameManager : MonoBehaviour
{
    public static MyGameManager instance;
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
    private float xSpawnLimit = 23f;  // 比25稍小，留出边界
    private float zSpawnLimit = 18f;  // 比20稍小

    void SpawnBalls()
    {
        for (int i = 0; i < ballCount; i++)
        {
            Vector3 spawnPosition = new Vector3(
                Random.Range(-xSpawnLimit, xSpawnLimit),
                0.5f,
                Random.Range(-zSpawnLimit, zSpawnLimit)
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
            Random.Range(-xSpawnLimit, xSpawnLimit),
            0.5f,
            Random.Range(-zSpawnLimit, zSpawnLimit)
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
                Debug.LogError("ScoreText reference is missing in MyGameManager!");
            }
        }
}
