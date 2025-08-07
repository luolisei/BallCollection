using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
#endif

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject ballPrefab;
    public int ballCount = 5;
    public float spawnArea = 20f;

    public Text scoreText;
    private int score = 0;

    public GameObject badBallPrefab; // 新增坏球预制体引用
    public int badBallCount = 3; // 坏球数量


    public GameObject winPanel; // 胜利UI面板
    private bool gameEnded = false;
    public int winScore = 10; // 胜利所需分数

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
        SpawnBadBalls();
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

    void SpawnBadBalls()
    {
        for (int i = 0; i < badBallCount; i++)
        {
            Vector3 spawnPosition = new Vector3(
                Random.Range(-spawnArea, spawnArea),
                0.5f,
                Random.Range(-spawnArea, spawnArea)
            );
            Instantiate(badBallPrefab, spawnPosition, Quaternion.identity);
        }
    }

    // 新增减分方法
    public void PenaltyBall()
    {
        score = Mathf.Max(0, score - 1); // 确保分数不低于0
        UpdateScoreText();
        SpawnNewBadBall(); // 生成新坏球
    }

    // 坏球重生方法
    void SpawnNewBadBall()
    {
        Vector3 spawnPosition = new Vector3(
            Random.Range(-spawnArea, spawnArea),
            0.5f,
            Random.Range(-spawnArea, spawnArea)
        );
        Instantiate(badBallPrefab, spawnPosition, Quaternion.identity);
    }
    void UpdateScoreText()
    {
            if (scoreText != null)
            {
                scoreText.text = "Score: " + score.ToString();
            // 检查胜利条件
            if (score >= winScore && !gameEnded)
            {
                GameWin();
            }
        }
            else
            {
                Debug.LogError("ScoreText reference is missing in GameManager!");
            }
        }


    void GameWin()
    {
        if (gameEnded) { return; }
        gameEnded = true;

        // 激活胜利UI
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("winPanel is not assigned in GameManager!");
        }

        // 停止玩家移动
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.enabled = false;
        }
        else
        {
            Debug.LogError("PlayerController not found!");
        }

        // 停止生成新球(可选)
        CancelInvoke();
        // 3秒后退出游戏
        Invoke("ExitGame", 3f);
    }
    void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

}
