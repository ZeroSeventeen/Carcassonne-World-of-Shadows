using UnityEngine;
using UnityEngine.UI;

public class PlayerResultEntry : MonoBehaviour
{
    public Text Name;
    public Text Score;
    public Image CrownImage;

    public void SetInfo(string name, string score)
    {
        Name.text = name;
        Score.text = score;
        CrownImage.enabled = false;
    }

    public void SetWinner()
    {
        Name.fontStyle = FontStyle.Bold;
        Score.fontStyle = FontStyle.Bold;
        CrownImage.enabled = true;
    }
}
