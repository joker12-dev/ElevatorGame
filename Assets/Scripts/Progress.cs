using UnityEngine;
using UnityEngine.UI;

public class Progress : MonoBehaviour
{
    public Slider slider;

    private void Start()
    {
        if (slider == null)
            slider = GetComponent<Slider>();
    }

    private void Update()
    {
        if (LevelManager.Instance == null || LevelManager.Instance.elevator == null)
            return;

        float start = LevelManager.Instance.startHeight;
        float finish = LevelManager.Instance.finishHeight;
        float current = LevelManager.Instance.elevator.position.y;

        // Tamamen güvenli hesaplama
        float progress = Mathf.InverseLerp(start, finish, current);

        slider.value = progress;
    }
}
