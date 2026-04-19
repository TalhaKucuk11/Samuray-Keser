using UnityEngine;
using System.Collections.Generic;

public class GroundGenerator : MonoBehaviour
{
    [Header("Zemin")]
    public GameObject groundPrefab;
    public float groundWidth = 5f;
    public int initialChunks = 10;

    [Header("Prop'lar")]
    public GameObject[] propPrefabs;
    [Range(0f, 1f)]
    public float propSpawnChance = 0.4f;
    public float propYOffset = 0.5f;

    private Transform cameraTransform;
    private float lastGroundX;
    private float firstGroundX;
    private float spawnAhead = 15f;
    private float despawnBehind = 15f;

    private List<GameObject> activeChunks = new List<GameObject>();

    void Start()
    {
        cameraTransform = Camera.main.transform;
        lastGroundX = cameraTransform.position.x - (initialChunks / 2f * groundWidth);
        firstGroundX = lastGroundX;

        for (int i = 0; i < initialChunks; i++)
            SpawnChunk();
    }

    void Update()
    {
        // Kamera ilerledikçe yeni chunk spawn et
        while (lastGroundX < cameraTransform.position.x + spawnAhead)
            SpawnChunk();

        // Geride kalan chunk'ları sil
        for (int i = activeChunks.Count - 1; i >= 0; i--)
        {
            if (activeChunks[i] == null)
            {
                activeChunks.RemoveAt(i);
                continue;
            }

            if (activeChunks[i].transform.position.x < cameraTransform.position.x - despawnBehind)
            {
                Destroy(activeChunks[i]);
                activeChunks.RemoveAt(i);
            }
        }
    }

    void SpawnChunk()
    {
        Vector3 spawnPos = new Vector3(lastGroundX, transform.position.y, 0);
        GameObject chunk = Instantiate(groundPrefab, spawnPos, Quaternion.identity);
        chunk.transform.SetParent(this.transform);
        activeChunks.Add(chunk);

        // Prop spawn
        if (propPrefabs.Length > 0 && Random.value < propSpawnChance)
        {
            int randomIndex = Random.Range(0, propPrefabs.Length);
            Vector3 propPos = new Vector3(
                lastGroundX,
                transform.position.y + propYOffset,
                0
            );
            GameObject prop = Instantiate(propPrefabs[randomIndex], propPos, Quaternion.identity);
            prop.transform.SetParent(chunk.transform);
        }

        lastGroundX += groundWidth;
    }
}