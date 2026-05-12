using UnityEngine;
using UnityEngine.UI;

public class ChipsPanel : MonoBehaviour
{
    public Image chipImage;
    public RectTransform panel;

    private int _imagesCount = 8;
    private Sprite _inactiveSprite;
    private Sprite _imageSprite;

    void Start()
    {
        enabled = false;
        _inactiveSprite = AssetsManager.InactiveChip;
    }

    public void ResetImages(MockPlayer player)
    {
        _imageSprite = AssetsManager.GetChip(player.Color, false);

        foreach (Transform child in panel)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < _imagesCount; i++)
        {
            Image newImage = Instantiate(chipImage, panel);
            newImage.sprite = _imageSprite;
            newImage.GetComponent<ChipImageEntry>().SetActiveSprite(_imageSprite);
        }

        BindImagesWithChips(player);
    }

    public void BindImagesWithChips(MockPlayer player)
    {
        var chips = player.Chips;

        for (int i = 0; i < chips.Count; i++)
        {
            chips[i].OnEmplaced += panel.GetChild(i).GetComponent<ChipImageEntry>().SetInactive;
            chips[i].OnReturned += panel.GetChild(i).GetComponent<ChipImageEntry>().SetActive;
        }
    }

    
}
