using UnityEngine;

public class HelicopterController : MonoBehaviour
{
   public Transform elevator;     // Asansör
    public Transform finishPoint;  // LevelManager’dan atanacak
    public float followDelay = 0.5f;
    public float smoothSpeed = 5f;
    public float riseSpeed = 10f;
    public float disappearHeight = 20f;

    private float delayedY;

    void Start()
    {
        if (elevator != null)
            delayedY = elevator.position.y;
    }

    void Update()
    {
        if (elevator == null) return;

        // --- Gecikmeli takip ---
        float targetY = elevator.position.y;
        delayedY = Mathf.Lerp(delayedY, targetY, Time.deltaTime / followDelay);
        Vector3 pos = transform.position;
        pos.y = delayedY;
        transform.position = pos;

        // --- Bitişe yaklaştığında yükselme ---
        if (finishPoint != null && elevator.position.y <= finishPoint.position.y + 2f)
        {
            transform.position += Vector3.up * riseSpeed * Time.deltaTime;

            if (transform.position.y > finishPoint.position.y + disappearHeight)
                Destroy(gameObject);
        }
    }
}
