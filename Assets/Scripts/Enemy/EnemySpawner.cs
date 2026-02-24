using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Settings")]
    public GameObject enemyPrefab;    // El prefab de l'enemic
    public float spawnInterval = 2f;  // Cada quants segons surt un enemic
    public float spawnRadius = 10f;   // Distància a la que apareixen del jugador

    Transform player;
    float timer;

    void Start()
    {
        // Busquem el jugador igual que fas tu a l'EnemyController
        var playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerMovement != null)
        {
            player = playerMovement.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0;
        }
    }

    void SpawnEnemy()
    {
        // 1. Generem una direcció aleatòria (un vector de 360 graus)
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        // 2. Multipliquem la direcció pel radi per allunyar-lo del jugador
        Vector3 spawnPosition = player.position + (Vector3)(randomDirection * spawnRadius);

        // 3. Creem l'enemic en aquesta posició
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}