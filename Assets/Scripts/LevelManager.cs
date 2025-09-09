using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    [HideInInspector] public Transform elevator;
    [HideInInspector] public float startHeight;
    [HideInInspector] public float finishHeight;
    public Spawner spawner;
    public Transform spawnPoint;
    public GameObject player;

    private int currentLevel = 0;
    private GameObject currentLevelParent;

    [Header("Level Settings")]
    public float heightIncrease = 30f;
    public int baseObstacleCount = 5;
    public int obstacleIncreaseInterval = 2;

    [Header("Spacing Settings")]
    public float baseSpacing = 8f;
    public float spacingDecrease = 0.2f;
    public float minSpacing = 5f;

    [Header("Passenger Settings")]
    public GameObject[] passengerPrefabs;
    public int passengersPerLevel = 5;
    public Transform passengersParent;

    public static LevelManager Instance;
    public Transform exitTarget;
    private int totalPassengers;
    private int arrivedPassengers;

    public Passanger[] passengers;
    public GameObject[] Skins;

    [Header("Level Texts")]
    public Text currentText;
    public Text nextText;

    private const string LEVEL_KEY = "CurrentLevel";

    [Header("Environment Settings")]
    public GameObject cloudPrefab;
    private GameObject currentCloud;
    public GameObject helicopterPrefab;   // 🚁 Helikopter prefab
    private GameObject currentHelicopter;

    public Material material;
    public Material darkMaterial;
    public float darknessFactor = 0.5f;

    public Image backgroundImage;

    public int score = 0;

    void Awake()
    {
        Instance = this;

        // Kaydedilen leveli yükle
        currentLevel = PlayerPrefs.GetInt(LEVEL_KEY, 0);
    }

    public void Start()
    {
        Application.targetFrameRate = 120;
        LoadLevel();
    }

    public void LoadLevel()
    {
        foreach (var item in Skins)
            item.SetActive(false);

        if (currentLevelParent != null)
            Destroy(currentLevelParent);

        float startY = spawnPoint.position.y + (currentLevel * heightIncrease);

        Camera.main.transform.localPosition = new Vector3(Camera.main.transform.localPosition.x, startY, Camera.main.transform.localPosition.z);

        // Player reset
        player.transform.position = new Vector3(0, startY, 0);
        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;

        if (cloudPrefab != null)
        {
            if (currentCloud != null) Destroy(currentCloud);
            Vector3 prefabPos = cloudPrefab.transform.position;
            currentCloud = Instantiate(cloudPrefab, new Vector3(prefabPos.x, startY, prefabPos.z), Quaternion.identity);
        }
        if (helicopterPrefab != null)
        {
            if (currentHelicopter != null) Destroy(currentHelicopter);

            Vector3 heliPos = helicopterPrefab.transform.position;
            currentHelicopter = Instantiate(
                helicopterPrefab,
                new Vector3(heliPos.x, startY + 10f, heliPos.z), // Asansörün biraz üstünde
                Quaternion.identity
            );

        }

        elevator = player.transform;
        startHeight = startY;

        // Engel sayısı
        float spacing = baseSpacing;
        int obstacleCount = baseObstacleCount + Mathf.FloorToInt(currentLevel / 3f);

        // Yeni level spawn et
        currentLevelParent = spawner.SpawnObstacles(startY, obstacleCount, spacing);

        // Kamera için finishPoint
        Transform finish = currentLevelParent.transform.Find("FinishZone");
        if (finish != null)
        {
            Camera.main.GetComponent<CameraFollow>().finishPoint = finish;
            finishHeight = finish.position.y;

            SpawnHelicopter(startY, finish);
        }
        Transform exit = currentLevelParent.transform.Find("FinishZone/ExitTarget");
        if (exit != null)
            exitTarget = exit;

        // Yolcuları spawn et
        SpawnPassengers();

        Debug.Log("Level " + (currentLevel + 1) + " başladı! Engel sayısı: " + obstacleCount + ", spacing: " + spacing);

        int skin = Random.Range(0, Skins.Length);
        Skins[skin].SetActive(true);

        currentText.text = (currentLevel + 1).ToString();
        nextText.text = (currentLevel + 2).ToString();

        if (material == null)
            material = GetComponent<Material>();

        // Rastgele renk oluştur
        Color randomColor = new Color(Random.value, Random.value, Random.value);

        // Materyale uygula
        material.color = randomColor;

        if (darkMaterial != null)
        {
            // Koyu renk = ana rengin bir çarpanı
            Color darkColor = randomColor * darknessFactor;
            darkMaterial.color = darkColor;
            backgroundImage.color = darkColor;
        }
    }

    private void SpawnPassengers()
    {
        if (passengersParent == null)
        {
            Debug.LogError("PassengersParent atanmadı!");
            return;
        }

        foreach (Transform child in passengersParent)
            Destroy(child.gameObject);

        passengers = new Passanger[passengersPerLevel];

        for (int i = 0; i < passengersPerLevel; i++)
        {
            GameObject prefab = passengerPrefabs[Random.Range(0, passengerPrefabs.Length)];
            GameObject p = Instantiate(prefab, passengersParent);
            passengers[i] = p.GetComponent<Passanger>();
        }
    }

    private void SpawnHelicopter(float startY, Transform finish)
    {
        if (helicopterPrefab == null) return;

        if (currentHelicopter != null) Destroy(currentHelicopter);

        Vector3 prefabPos = helicopterPrefab.transform.position;
        Vector3 spawnPos = new Vector3(prefabPos.x, startY + 10f, prefabPos.z);

        currentHelicopter = Instantiate(helicopterPrefab, spawnPos, Quaternion.identity);

        HelicopterController hc = currentHelicopter.GetComponent<HelicopterController>();
        if (hc != null)
        {
            hc.elevator = elevator;   // Asansör referansı
            hc.finishPoint = finish;  // Finish referansı
        }

        currentHelicopter.name = "Helicopter";
    }

    public void RegisterPassengers()
    {
        totalPassengers = passengers.Length;
        arrivedPassengers = 0;

        foreach (var p in passengers)
            p.RunTo(exitTarget);
    }

    public void PassengerArrived()
    {
        arrivedPassengers++;
        if (arrivedPassengers >= totalPassengers)
            NextLevel();
    }

    void NextLevel()
    {
        Debug.Log("Tüm yolcular ulaştı! Yeni levele geçiliyor...");
        LevelComplete();
    }

    public void LevelComplete()
    {
        currentLevel++;

        // 🔑 Kaydet
        PlayerPrefs.SetInt(LEVEL_KEY, currentLevel);
        PlayerPrefs.Save();

        LoadLevel();
    }

    // Eğer sıfırdan başlatmak istersen
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(LEVEL_KEY);
        currentLevel = 0;
        LoadLevel();
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Skor: " + score);
    }

    public void ResetScore()
    {
        score = 0;
        Debug.Log("Skor sıfırlandı!");
    }
}
