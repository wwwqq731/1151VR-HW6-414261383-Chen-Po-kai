using UnityEngine;

public class ItemFactory : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("生成參數（可調整）")]
    public float spawnInterval = 1.2f;
    public float fallSpeed = 5f;
    [Range(0f, 1f)]
    public float bombRate = 0.25f;

    [Header("生成位置範圍（九宮格上方）")]
    public float spawnY = 6f;
    public float minX = -1f;
    public float maxX = 1f;
    public float minZ = -1f;
    public float maxZ = 1f;
    public bool snapToGrid = true;

    private float timer;
    private bool isSpawning = true;

    private void Update()
    {
        if (!isSpawning) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnItem();
        }
    }

    private void SpawnItem()
    {
        bool spawnBomb = Random.value < bombRate;
        GameObject prefab = spawnBomb ? bombPrefab : applePrefab;
        if (prefab == null) return;

        float x = Random.Range(minX, maxX);
        float z = Random.Range(minZ, maxZ);

        if (snapToGrid)
        {
            x = Mathf.Round(x);
            z = Mathf.Round(z);
        }

        Vector3 spawnPos = new Vector3(x, spawnY, z);
        GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

        FallingObject falling = obj.GetComponent<FallingObject>();
        if (falling != null)
        {
            falling.Initialize(fallSpeed);
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    public void SetDifficulty(float newInterval, float newSpeed, float newBombRate)
    {
        spawnInterval = Mathf.Max(0.25f, newInterval);
        fallSpeed = newSpeed;
        bombRate = Mathf.Clamp01(newBombRate);
    }
}