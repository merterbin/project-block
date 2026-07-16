using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    public GameObject[] blockPrefabs;
    public Transform[] spawnPositions;

    void Start()
    {
        SpawnBlocks();
    }

    void SpawnBlocks()
    {
        for (int i = 0; i < spawnPositions.Length; i++)
        {
            GameObject block = Instantiate(blockPrefabs[Random.Range(0, blockPrefabs.Length)], spawnPositions[i].position, Quaternion.identity);
            block.transform.position = new Vector3(block.transform.position.x, block.transform.position.y, 0); // Z=0 olmalý
        }
    }
}
