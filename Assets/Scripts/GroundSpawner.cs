using UnityEngine;

public class GroundSpawner : MonoBehaviour
{
    [SerializeField] GameObject groundTile;
    Vector3 nextSpawnPoint;

    public void SpawnTile(bool spawnItems) {
        GameObject temp = Instantiate(groundTile, nextSpawnPoint, Quaternion.identity); //spawn object, params are sprite to spawn, location and rotation
        nextSpawnPoint = temp.transform.GetChild(1).transform.position;

        if(spawnItems) {
            temp.GetComponent<GroundTile>().SpawnObstacle();
            temp.GetComponent<GroundTile>().SpawnCoins();
        }
    }

    void Start()
    {
        for(int i = 0; i<=15; i++){
            if (i<3) {
                SpawnTile(false);
            }
            else {
                SpawnTile(true);
            }
        }
    }

    void Update()
    {
        
    }
}
