using UnityEngine;

public class ObstacleCleaner : MonoBehaviour
{
    private Transform player;
    public float destroyDistance = 20f; // Asansör engelin 20 birim altına indiğinde yok et

    void Start()
    {
        // LevelManager içindeki player’ı bul
        player = LevelManager.Instance.player.transform;
    }

    void Update()
    {
        if (player == null) return;

        // Eğer player engelin altındaysa ve yeterince uzaksa yok et
        if (player.position.y < transform.position.y - destroyDistance)
        {
            Destroy(gameObject);
        }
    }
}
