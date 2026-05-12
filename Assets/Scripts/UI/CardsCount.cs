using UnityEngine;
using UnityEngine.UI;

public class CardsCount : MonoBehaviour
{
    public Text cardsCountText;

    public void UpdateText(string newText)
    {
        cardsCountText.text = newText;
    }

    public void ChangeActive()
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }
}
