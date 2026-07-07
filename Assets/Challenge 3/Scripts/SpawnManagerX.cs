using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    [SerializeField] private int xPosition = 30;
    [SerializeField] private int yPositionMin = 5;
    [SerializeField] private int yPositionMax = 15;
    [SerializeField] private int zPosition = 0;
    public GameObject[] objectPrefabs;
    private float spawnDelay = 2;
    private float spawnInterval = 1.5f;

    private PlayerControllerX playerControllerScript;

    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating(nameof(SpawnObjects), spawnDelay, spawnInterval);
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerControllerX>();
    }

    // Spawn obstacles
    public void SpawnObjects()
    {
        // If game is still active, spawn new object
        if (!playerControllerScript.GameOver)
        {
            // Set random spawn location and random object index
            Vector3 spawnLocation = new Vector3(xPosition, Random.Range(yPositionMin, yPositionMax), zPosition);
            int index = Random.Range(0, objectPrefabs.Length);

            Instantiate(objectPrefabs[index], spawnLocation, objectPrefabs[index].transform.rotation);
        }
    }
}
