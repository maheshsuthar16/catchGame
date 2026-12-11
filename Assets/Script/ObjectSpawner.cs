using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject starPrefab;
    public float spawnInterval= 1f;
    public float spawnRange = 7f;
    private float timer = 0f;
    

    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= spawnInterval)
        {
            SpawnStar();
            timer = 0f;
        }
    }
    void SpawnStar()
    {
        float randomX = Random.Range(-spawnRange, spawnRange);
        Vector3 spawnPosition= new Vector3(randomX,transform.position.y,0f);
        Instantiate(starPrefab, spawnPosition,Quaternion.identity);

    }
}
