using System;
using UnityEngine;
using UnityEngine.UI;

public class SetDemiSpectatorButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private bool _isDemiSpectator = false;


    public int PlayerId { get; private set; }

    public event Action<int, bool> OnClicked;

    private void Awake()
    {
        if (_button == null)
            _button = GetComponent<Button>();

        _button.onClick.AddListener(HandleClick);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(HandleClick);
    }

    private void HandleClick()
    {
        _isDemiSpectator = !_isDemiSpectator;
        OnClicked?.Invoke(PlayerId, _isDemiSpectator);
    }

    public void Init(MockPlayer player)
    {
        PlayerId = player.Id;
        _isDemiSpectator = false;
    }
}