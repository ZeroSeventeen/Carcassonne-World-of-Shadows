using GameCore;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ShowSuitableButton : MonoBehaviour
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(ChangeShouldHighlightSuitable);
    }

    private void ChangeShouldHighlightSuitable()
    {
        GameUtils.ShouldHighlightSuitable = !GameUtils.ShouldHighlightSuitable;
    }
}
