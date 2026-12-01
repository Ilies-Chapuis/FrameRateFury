using System.Collections;
using UnityEngine;

// Fait apparaître les ennemis vague après vague, avec une difficulté qui monte
public class WaveManager : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private Enemy enemyPrefab;

    [Header("Vagues")]
    [Tooltip("0 = vagues infinies")]
    [SerializeField] private int maxWaves = 0;
    [SerializeField] private float delayBetweenWaves = 2f;

    [Header("Difficulté (par vague)")]
    [SerializeField] private int baseEnemyCount = 5;
    [SerializeField] private int extraEnemiesPerWave = 3;
    [SerializeField] private float baseSpawnInterval = 0.8f;
    [SerializeField] private float minSpawnInterval = 0.05f;
    [SerializeField] private float spawnIntervalDecayPerWave = 0.9f; // x0.9 à chaque vague
    [SerializeField] private float baseEnemySpeed = 2f;
    [SerializeField] private float extraSpeedPerWave = 0.15f;
    [SerializeField] private int extraHpEveryNWaves = 5;

    [Tooltip("Multiplicateur global (choix de difficulté du menu) : 1 = normal")]
    [SerializeField] private float difficultyMultiplier = 1f;

    [Header("Zone d'apparition")]
    [SerializeField] private float horizontalMargin = 0.5f;
    [SerializeField] private float spawnAboveScreen = 1f;

    public int CurrentWave { get; private set; }
    public int AliveEnemies { get; private set; }

    private Camera cam;

    // Appelable plus tard par le menu de difficulté
    public void SetDifficulty(float multiplier) => difficultyMultiplier = Mathf.Max(0.1f, multiplier);

    private void Start()
    {
        cam = Camera.main;
        StartCoroutine(RunWaves());
    }

    private IEnumerator RunWaves()
    {
        // Attend que la partie commence
        while (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            yield return null;

        while (true)
        {
            CurrentWave++;
            GameManager.Instance.SetWave(CurrentWave);

            int count = Mathf.RoundToInt((baseEnemyCount + extraEnemiesPerWave * (CurrentWave - 1)) * difficultyMultiplier);
            float interval = Mathf.Max(minSpawnInterval,
                baseSpawnInterval * Mathf.Pow(spawnIntervalDecayPerWave, CurrentWave - 1) / difficultyMultiplier);

            for (int i = 0; i < count; i++)
            {
                if (IsGameFinished()) yield break;
                SpawnEnemy();
                yield return WaitScaled(interval);
            }

            // Vague finie quand tous ses ennemis ont disparu (tués ou sortis de l'écran)
            while (AliveEnemies > 0)
            {
                if (IsGameFinished()) yield break;
                yield return null;
            }

            if (maxWaves > 0 && CurrentWave >= maxWaves)
            {
                GameManager.Instance.Win();
                yield break;
            }

            yield return WaitScaled(delayBetweenWaves);
        }
    }

    // Attente qui s'arrête pendant la pause
    private IEnumerator WaitScaled(float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            t += Time.deltaTime;
            yield return null;
        }
    }

    private bool IsGameFinished()
    {
        GameState s = GameManager.Instance.State;
        return s == GameState.GameOver || s == GameState.Victory;
    }

    private void SpawnEnemy()
    {
        Vector3 min = cam.ViewportToWorldPoint(Vector3.zero);
        Vector3 max = cam.ViewportToWorldPoint(Vector3.one);

        float x = Random.Range(min.x + horizontalMargin, max.x - horizontalMargin);
        float y = max.y + spawnAboveScreen;

        float speed = (baseEnemySpeed + extraSpeedPerWave * (CurrentWave - 1)) * difficultyMultiplier;
        int hp = 1 + (extraHpEveryNWaves > 0 ? (CurrentWave - 1) / extraHpEveryNWaves : 0);

        Enemy enemy = CreateEnemy(new Vector3(x, y, 0f));
        enemy.Init(hp, speed, min.y - spawnAboveScreen);
        enemy.Released += OnEnemyReleased;
        AliveEnemies++;
    }

    private void OnEnemyReleased(Enemy enemy)
    {
        enemy.Released -= OnEnemyReleased;
        AliveEnemies--;
        DisposeEnemy(enemy);
    }

    private Enemy CreateEnemy(Vector3 position)
    {
        return Instantiate(enemyPrefab, position, Quaternion.identity);
    }

    private void DisposeEnemy(Enemy enemy)
    {
        Destroy(enemy.gameObject);
    }
}
