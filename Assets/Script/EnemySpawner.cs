/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject enemyPrefab;
    public Transform player;
    public Transform plane;

    [Header("Spawn Settings")]
    public int initialEnemyCount = 1;
    public float minSpawnDistance = 15f;
    public float maxSpawnDistance = 40f;
    public float spawnDelay = 0.5f;

    [Header("Audio Settings")]
    public AudioSource audioSource;      // مصدر الصوت
    public AudioClip spawnSound;         // صوت توليد الزومبي


    private int currentWave = 1;
    private int enemiesToSpawn;
    private int aliveEnemies = 0;

    void Start()
    {
        enemiesToSpawn = initialEnemyCount;
        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        Debug.Log($"🔹 بدء الموجة رقم {currentWave} بعدد {enemiesToSpawn} أعداء.");

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Vector3 spawnPos = GetRandomSpawnPosition();
            GameObject enemyObj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

            // 🎯 تشغيل صوت التولي
            // 🎵 تشغيل صوت توليد الزومبي
            if (audioSource && spawnSound)
            {
                audioSource.PlayOneShot(spawnSound);
            }


            AdjustToGround(enemyObj);

            // ربط العدو بالـ Spawner
            Enemy enemyScript = enemyObj.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.Initialize(this);
            }

            aliveEnemies++;
            yield return new WaitForSeconds(spawnDelay);
        }
    }

    public void OnEnemyDied()
    {
        aliveEnemies--;

        if (aliveEnemies <= 0)
        {
            currentWave++;
            enemiesToSpawn = currentWave;
            StartCoroutine(SpawnWave());
        }
    }

    Vector3 GetRandomSpawnPosition()
    {
        Vector3 randomDir = Random.insideUnitSphere.normalized;
        randomDir.y = 0;
        float distance = Random.Range(minSpawnDistance, maxSpawnDistance);
        Vector3 spawnPos = player.position + randomDir * distance;
        spawnPos.y = plane.position.y + 5f;
        return spawnPos;
    }

    void AdjustToGround(GameObject enemy)
    {
        RaycastHit hit;
        if (Physics.Raycast(enemy.transform.position, Vector3.down, out hit, 20f))
            enemy.transform.position = hit.point;
    }
}
