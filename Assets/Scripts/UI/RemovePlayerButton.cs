using System;
using UnityEngine;
using UnityEngine.UI;

public class RemovePlayerButtonUI : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _image;

    public int PlayerId { get; private set; }

    public event Action<int> OnClicked;

    private void Awake()
    {
        if (_button == null)
            _button = GetComponent<Button>();

        if (_image == null)
            _image = GetComponent<Image>();

        _button.onClick.AddListener(HandleClick);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(HandleClick);
    }

    private void HandleClick()
    {
        OnClicked?.Invoke(PlayerId);
    }

    public void Init(MockPlayer player)
    {
        PlayerId = player.Id;
        _image.sprite = AssetsManager.GetExitSprite(player.Color);
    }
}