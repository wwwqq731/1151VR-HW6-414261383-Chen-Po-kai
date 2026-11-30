using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("遊戲設定")]
    public float totalTime = 60f;
    public int appleScore = 10;
    public int bombPenalty = -10;

    [Header("難度曲線（隨時間推進逐步變難）")]
    public float startInterval = 1.2f;
    public float minInterval = 0.35f;
    public float startSpeed = 5f;
    public float maxSpeed = 12f;
    public float startBombRate = 0.2f;
    public float maxBombRate = 0.6f;

    [Header("物件與 UI 連線")]
    public ItemFactory factory;
    public BasketController basket;
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public GameObject gameOverPanel;

    private int score;
    private float remainingTime;
    public bool IsGameOver { get; private set; }

    private void Start()
    {
        score = 0;
        remainingTime = totalTime;
        IsGameOver = false;

        if (basket != null)
        {
            basket.director = this;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateUI();
    }

    private void Update()
    {
        if (IsGameOver) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }

        ApplyDifficultyCurve();
        UpdateUI();
    }

    private void ApplyDifficultyCurve()
    {
        if (factory == null || totalTime <= 0f) return;

        // progress 從 0 推進到 1
        float progress = 1f - Mathf.Clamp01(remainingTime / totalTime);

        float currentInterval = Mathf.Lerp(startInterval, minInterval, progress);
        float currentSpeed = Mathf.Lerp(startSpeed, maxSpeed, progress);
        float currentBombRate = Mathf.Lerp(startBombRate, maxBombRate, progress);

        factory.SetDifficulty(currentInterval, currentSpeed, currentBombRate);
    }

    public void OnCatchApple()
    {
        if (IsGameOver) return;
        score += appleScore;
        UpdateUI();
    }

    public void OnCatchBomb()
    {
        if (IsGameOver) return;
        score += bombPenalty;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }

        if (timerText != null)
        {
            timerText.text = $"Time: {Mathf.CeilToInt(remainingTime)}";
        }
    }

    private void EndGame()
    {
        IsGameOver = true;
        factory?.StopSpawning();

        // 清除場上殘留掉落物
        foreach (FallingObject obj in FindObjectsByType<FallingObject>())
        {
            Destroy(obj.gameObject);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        UpdateUI();
    }
}