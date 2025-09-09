using UnityEngine;

public class Spawner : MonoBehaviour
{
   public GameObject[] obstaclePrefabs;
    public GameObject finishPrefab;
    public float xRange = 3f;

    public Transform SpawnPos;

    public GameObject SpawnObstacles(float startY, int obstacleCount, float spacing)
    {
        GameObject levelParent = new GameObject("Level_" + (obstacleCount));

        for (int i = 0; i < obstacleCount; i++)
        {
            GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];

            float yPos = startY - (i + 1) * spacing;
            Vector3 spawnPos = new Vector3(SpawnPos.transform.localPosition.x, yPos, 0);

            GameObject obstacle = Object.Instantiate(prefab, spawnPos, Quaternion.identity);
            obstacle.transform.parent = levelParent.transform;
        }

        // En alta Finish prefabı
        float finishY = startY - (obstacleCount + 1) * spacing;
        Vector3 finishPos = new Vector3(0, finishY, 0);
        GameObject finish = Object.Instantiate(finishPrefab, finishPos, Quaternion.identity);
        finish.name = "FinishZone"; // Clone ismini temizle
        finish.transform.parent = levelParent.transform;

        return levelParent;
    }
}
