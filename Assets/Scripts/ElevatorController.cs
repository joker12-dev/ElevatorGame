using UnityEngine;

public class ElevatorController : MonoBehaviour
{
    public Rigidbody rb;
    public Transform model;       // Titreme uygulanacak child obje

    public float acceleration = 10f;
    public float deceleration = 15f;
    public float maxFallSpeed = 20f;
    private float currentSpeed = 0f;

    [Header("Shake Settings")]
    public float shakeThreshold = 1f;
    public float shakeAmount = 0.05f;
    public float shakeSpeed = 20f;

    private Vector3 originalLocalPos;


    private float noBrakeTime = 0f;
    private bool hasPower = false;


    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        rb.useGravity = false; // kontrol bizde
        if (model != null)
            originalLocalPos = model.localPosition;
    }

    void FixedUpdate()
    {

        if (GameManager.Instance.gameStarted) return;

        // --- Hareket ---
        if (Input.GetMouseButton(0))
        {
            currentSpeed -= deceleration * Time.deltaTime;
            noBrakeTime = 0f;
        }
        else
        {
            currentSpeed += acceleration * Time.deltaTime;
            noBrakeTime += Time.deltaTime;
            Debug.Log(noBrakeTime);
        }

        currentSpeed = Mathf.Clamp(currentSpeed, 0, maxFallSpeed);

        // physics değil, transform tabanlı hareket
        transform.position += Vector3.down * currentSpeed * Time.deltaTime;

        if (noBrakeTime >= 1f && !hasPower)
        {
            hasPower = true;
            Debug.Log("Asansör güç kazandı!");
            // Burada particle efekt veya parlama ekleyebilirsin
        }

        // --- Titreme sadece modelde ---
        if (model != null)
        {
            if (currentSpeed <= shakeThreshold)
            {
                float offsetX = (Mathf.PerlinNoise(Time.time * shakeSpeed, 0f) * 2f - 1f) * shakeAmount;
                float offsetZ = (Mathf.PerlinNoise(0f, Time.time * shakeSpeed) * 2f - 1f) * shakeAmount;
                model.localPosition = originalLocalPos + new Vector3(offsetX, 0, offsetZ);
            }
            else
            {
                model.localPosition = originalLocalPos;
            }
        }
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (hasPower)
            {
                Debug.Log("Engel parçalandı!");
                Destroy(collision.gameObject); // engeli yok et
                hasPower = false;
                noBrakeTime = 0f;
            }
            else
            {
                Debug.Log("Asansör çarptı, oyun bitti!");
                LevelManager.Instance.ResetScore();
                LevelManager.Instance.LoadLevel(); // leveli baştan başlat
            }
        }
    }
}
