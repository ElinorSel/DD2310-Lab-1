using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Vector2Int foodSpawnArea = new Vector2Int(44, 19);
    [SerializeField] private GameObject foodPrefab;
    void Start()
    {
        SpawnFood();
    }

    public void SpawnFood()
    {
        Vector3 randomPosition = new Vector3(
            Random.Range(-foodSpawnArea.x / 2, foodSpawnArea.x / 2),
            Random.Range(-foodSpawnArea.y / 2, foodSpawnArea.y / 2),
            0
        );

        Instantiate(foodPrefab, randomPosition, Quaternion.identity);

    }


    
}
