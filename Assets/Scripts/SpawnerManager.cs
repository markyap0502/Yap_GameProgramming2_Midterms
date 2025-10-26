using System.Collections;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class SpawnerManager : MonoBehaviour
{
    [SerializeField]
    private GameObject enemy, coin;
    private float coinInterval, enemyInterval;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        coinInterval = 2f;
        enemyInterval = 3f;
        StartCoroutine(spawnObject(coin, coinInterval));
        StartCoroutine(spawnObject(enemy, enemyInterval));
    }
    
    private IEnumerator spawnObject(GameObject obj, float interval)
    {
        yield return new WaitForSeconds(interval);
        float[] xSources = { -10f, 10f };
        Vector3 source = new Vector3(xSources[Random.Range(0, 2)], Random.Range(-2f, 2f), 0f);
        Instantiate(obj, source, Quaternion.identity);
        StartCoroutine(spawnObject(obj, interval));
    }
}
