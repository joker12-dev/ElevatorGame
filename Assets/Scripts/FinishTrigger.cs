using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class FinishTrigger : MonoBehaviour
{
    public Sprite successSprite;   // Başarıyla bitiş fotoğrafı
    public Sprite failSprite; 
    public Image newspaperImage;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LevelManager.Instance.RegisterPassengers();
            StartCoroutine(TakeScreenshot((Texture2D tex) =>
            {
                Sprite s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * 0.5f);
                newspaperImage.sprite = s;
            }));
        }
    }
    public IEnumerator TakeScreenshot(System.Action<Texture2D> callback)
    {
        yield return new WaitForEndOfFrame();

        Texture2D screen = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screen.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screen.Apply();

        callback(screen);
    }
    
    public void ShowNewspaper(bool success)
    {
        gameObject.SetActive(true); // UI Panel açılır

        if (success)
            newspaperImage.sprite = successSprite;
        else
            newspaperImage.sprite = failSprite;
    }
}

