using UnityEngine;

public class GroundTile : MonoBehaviour
{

    GroundSpawner groundSpawner;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        groundSpawner = GameObject.FindObjectOfType<GroundSpawner>();
        SpawnObstacle();
        SpawnCoin();

    }

    private void OnTriggerExit(Collider other)
    {
        groundSpawner.spawnGround();
        Destroy(gameObject, 2);
    }
    // Update is called once per frame
    void Update()
    {

    }

    public GameObject obstaclePrefab;

    void SpawnObstacle()
    {
        int randomIndex = Random.Range(0, 3);
        Transform spawnPoint = transform.GetChild(randomIndex).transform;
        Instantiate(obstaclePrefab, spawnPoint.position, Quaternion.identity, transform);
    }

    public GameObject coinPrefab;

    void SpawnCoin()
    {
        int coindToSpawn = 10;
        for (int i = 0; i < coindToSpawn; i++)
        {
            GameObject temp = Instantiate(coinPrefab);
            temp.transform.position = GetRandomPointInCollider(GetComponent<Collider>());
        }
        
        Vector3 GetRandomPointInCollider(Collider collider)
        {
            Vector3 point = new Vector3(
                Random.Range(collider.bounds.min.x, collider.bounds.max.x),
                Random.Range(collider.bounds.min.y, collider.bounds.max.y),
                Random.Range(collider.bounds.min.z, collider.bounds.max.z)
            );
            if (point != collider.ClosestPoint(point))
            {
                point = GetRandomPointInCollider(collider);
            }
            point.y = 1;
            return point;
        }
    }
}
