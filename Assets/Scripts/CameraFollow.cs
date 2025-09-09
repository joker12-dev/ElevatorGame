using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;          // Asansör
    public Vector3 startOffset = new Vector3(-6.393764f, -3, 7.643632f);  // Alt çapraz
    public Vector3 finishOffset = new Vector3(-4.13f, 6.3f, 5.01f); // Üst çapraz
    public float smoothSpeed = 5f;
    public float switchDistance = 10f; // Finish ile bu mesafeden daha yakınsa açı geçişi başlar

    [HideInInspector]
    public Transform finishPoint;

    void FixedUpdate()
    {
        Follow();
    }
    void Follow()
    {
        if (target == null || finishPoint == null) return;

        Vector3 desiredOffset = startOffset;

        // Finish ile aradaki mesafe
        float distanceToFinish = Mathf.Abs(finishPoint.position.y - target.position.y);

        if (distanceToFinish <= switchDistance)
        {
            // Mesafe azaldıkça offset üst açıya doğru geçsin
            float t = 1f - (distanceToFinish / switchDistance); // 0→başta, 1→çok yakın
            desiredOffset = Vector3.Lerp(startOffset, finishOffset, t);
        }

        Vector3 desiredPosition = target.position + desiredOffset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.LookAt(target);
    }
}
