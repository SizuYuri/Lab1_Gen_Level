using System.Collections.Generic;
using UnityEngine;

public class LevelGeneratorInfinite : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject[] platformPrefabs;

    [Header("Generation Settings")]
    [SerializeField] private float stepDistance = 2.5f;
    [SerializeField] private int initialPlatforms = 8;
    [SerializeField] private float generationThreshold = 8f;
    [SerializeField] private float removeThreshold = 15f;
    [SerializeField, Range(0f, 1f)] private float obstacleChance = 0.3f;

    [Header("Layout Settings")]
    [SerializeField] private float minXOffset = -2f;
    [SerializeField] private float maxXOffset = 2f;
    [SerializeField] private bool useRandomXOffset = false;

    [Header("References")]
    [SerializeField] private Transform player;

    private readonly List<GameObject> spawnedPlatforms = new();

    private void Start()
    {
        if (player == null)
        {
            Debug.LogError("Player reference is not assigned in LevelGeneratorInfinite!");
            return;
        }

        for (int i = 0; i < initialPlatforms; i++)
        {
            GenerateNextPlatform();
        }
    }

    private void Update()
    {
        if (player == null || spawnedPlatforms.Count == 0)
            return;

        float playerZ = player.position.z;
        float lastPlatformZ = spawnedPlatforms[^1].transform.position.z;

        if (lastPlatformZ - playerZ < generationThreshold)
        {
            GenerateNextPlatform();
        }

        if (spawnedPlatforms[0].transform.position.z < playerZ - removeThreshold)
        {
            Destroy(spawnedPlatforms[0]);
            spawnedPlatforms.RemoveAt(0);
        }
    }

    private void GenerateNextPlatform()
    {
        float zPos = 0f;

        if (spawnedPlatforms.Count > 0)
        {
            zPos = spawnedPlatforms[^1].transform.position.z + stepDistance;
        }

        float xPos = 0f;
        if (useRandomXOffset)
        {
            xPos = Random.Range(minXOffset, maxXOffset);
        }

        Vector3 spawnPosition = new(xPos, 0f, zPos);

        int prefabIndex = 0;

        if (spawnedPlatforms.Count > 0 && Random.value < obstacleChance)
        {
            prefabIndex = 1;
        }

        GameObject newPlatform = Instantiate(platformPrefabs[prefabIndex], spawnPosition, Quaternion.identity);
        spawnedPlatforms.Add(newPlatform);
    }
}