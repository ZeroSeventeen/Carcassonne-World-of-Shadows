using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RemovePlayerPanel : MonoBehaviour
{
    private const int maxChildren = 5;

    [Header("References")]
    [SerializeField] private FreezeRemovePanel _freezeRemovePanelPrefab;
    [SerializeField] private GameObject _mockPanelPrefab;
    [SerializeField] private Transform _container;

    public event Action<int> OnRemovePlayerWithId;
    public event Action<int, bool> OnSetDemiSpectatorForId;

    private readonly List<FreezeRemovePanel> _buttons = new();
    private List<MockPlayer> _players;

    private void OnDisable()
    {
        ClearButtons();
    }

    public void Setup(List<MockPlayer> players)
    {
        _players = players;
        BuildButtons();
    }

    private void BuildButtons()
    {
        ClearButtons();

        if (_freezeRemovePanelPrefab == null || _container == null)
        {
            return;
        }

        if (_players == null)
            return;

        foreach (var p in _players)
        {
            var panel = Instantiate(_freezeRemovePanelPrefab, _container);
            panel.Init(p);
            panel.OnRemoveClicked += HandleRemoveClicked;
            panel.OnDemiSpectatorClicked += HandleDemiSpectatorClicked;

            _buttons.Add(panel);
        }

        AddMockPanels(_buttons.Count);
    }

    private void ClearButtons()
    {
        foreach (var btn in _buttons)
        {
            if (btn != null)
            {
                btn.OnRemoveClicked -= HandleRemoveClicked;
                btn.OnDemiSpectatorClicked -= HandleDemiSpectatorClicked;
            }
        }

        int count = _container.childCount - 1;

        for (int i = count; i > 0; i--)
        {
            Transform child = _container.GetChild(i);
            Destroy(child.gameObject);
        }

        _buttons.Clear();
    }

    private void AddMockPanels(int buttonsCount)
    {
        for (int i = 0; i < maxChildren - buttonsCount; i++)
        {
            Instantiate(_mockPanelPrefab, _container);
        }
    }

    public void RemoveButton(int id)
    {
        var btn = _buttons.Where(button => button.PlayerId == id);

        if (btn == null)
            return;

        var button = btn.ToArray()[0];
        
        if (_buttons.Contains(button))
            _buttons.Remove(button);

        Destroy(button.gameObject);
        Instantiate(_mockPanelPrefab, _container);
    }

    private void HandleRemoveClicked(int playerId)
    {
        OnRemovePlayerWithId?.Invoke(playerId);
    }

    private void HandleDemiSpectatorClicked(int playerId, bool isDemiSpectator)
    {
        OnSetDemiSpectatorForId?.Invoke(playerId, isDemiSpectator);
    }
}
