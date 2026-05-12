using UnityEngine;
using UnityEngine.UI;

public class LogEntry : MonoBehaviour
{
    public Text content;
    public Image tileImage;

    public void SetText(string text)
    {
        content.text = text;
        tileImage.gameObject.SetActive(false);
    }

    public void SetImage(Sprite sprite)
    {
        tileImage.sprite = sprite;
        tileImage.gameObject.SetActive(true);
    }
}
