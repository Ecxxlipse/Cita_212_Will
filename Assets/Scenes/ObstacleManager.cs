using UnityEngine;
using System.Collections;

public class ObstacleManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] GameObject obstaclePrefab;
    [SerializeField] float minDelay = 1f;
    [SerializeField] float maxDelay = 2f;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private void StartCoroutine(IEnumerable enumerable)
    {
        throw new System.NotImplementedException();
    }

    IEnumerable SpawnLoop()
    {
        while (true)
        {
            SpawnObstacle();
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
        }
    }

    void SpawnObstacle()
    {
        float x = Random.Range(-8f, 8f);
        float y = Random.Range(-4f, 4f);
        Vector3 SpawnPos = new Vector3(x, y, 0f);
        Instantiate(obstaclePrefab, SpawnPos, Quaternion.identity);
    }
    // Update is called once per frame
    void Update()
    {

    }
}
