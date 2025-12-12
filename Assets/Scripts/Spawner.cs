using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] enemies;
    public float MinXPosition;
    public float MaxXPosition;
    public int EnemiesCount;
    public int MaxEnemiesCount = 3;
    public float SpawnCooldown = 5f;
    public float LastTimeSpawn;
    private Vector3 SpawnLocation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float XPosition = Random.Range(MinXPosition, MaxXPosition);
         SpawnLocation = new Vector3 (XPosition, -3.5f, 0);
        EnemiesCount = FindObjectsByType<Enemies>(FindObjectsSortMode.None).Length;
       
        if( EnemiesCount < MaxEnemiesCount && Time.time > LastTimeSpawn + SpawnCooldown )
        {
            SpawnEnemy();
            LastTimeSpawn = Time.time;
        }
    }
    public void SpawnEnemy()
    {
        Instantiate(enemies[0],SpawnLocation,Quaternion.identity);
    }
}
