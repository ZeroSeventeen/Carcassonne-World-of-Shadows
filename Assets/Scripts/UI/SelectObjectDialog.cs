using GameCore;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectObjectDialog : MonoBehaviour
{
    public GameObject dialogPanel;     
    public Transform listContainer; 
    public Toggle togglePrefab;
    public Button acceptButton;
    public Button cancelButton;

    public event Action<(string, IEnumerable<Cell>)> OnAccept;
    public event Action OnReject;
    public event Action<IEnumerable<Position>> OnShouldHighlight;
    public event Action<IEnumerable<Position>> OnShouldDehighlight;

    private List<Toggle> _toggles = new List<Toggle>();
    private List<(string, IEnumerable<Cell>)> _objects = new List<(string, IEnumerable<Cell>)>();
    private int _selectedIndex = -1;
    private (string, IEnumerable<Cell>) _selectedObject;

    public (string, IEnumerable<Cell>) SelectedObject => _selectedObject;

    private void Awake()
    {
        if (dialogPanel != null)
            dialogPanel.SetActive(false);

        if (acceptButton != null)
            acceptButton.onClick.AddListener(OnAcceptClicked);

        if (cancelButton != null)
            cancelButton.onClick.AddListener(OnCancelClicked);
    }

    public void OpenDialog(List<(string, IEnumerable<Cell>)> objects)
    {
        _objects = objects;

        if (dialogPanel == null || togglePrefab == null || listContainer == null)
        {
            return;
        }

        foreach (Transform child in listContainer)
        {
            Destroy(child.gameObject);
        }
        
        _toggles.Clear();
        _selectedIndex = -1;

        for (int i = 0; i < objects.Count; i++)
        {
            int index = i;

            Toggle t = Instantiate(togglePrefab, listContainer);
            t.isOn = false;
            _toggles.Add(t);

            Text label = t.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.text = objects[i].Item1;
            }

            t.onValueChanged.AddListener(isOn =>
            {
                if (isOn)
                {
                    for (int j = 0; j < _toggles.Count; j++)
                    {
                        if (j != index)
                            _toggles[j].isOn = false;
                    }

                    if (_selectedIndex != -1)
                    {
                        OnShouldDehighlight?.Invoke(GameUtils.CellsToPositions(_objects[_selectedIndex].Item2));
                    }
                    
                    _selectedIndex = index;

                    OnShouldHighlight?.Invoke(GameUtils.CellsToPositions(_objects[_selectedIndex].Item2));
                }
                else
                {
                    if (_selectedIndex == index)
                    {
                        OnShouldDehighlight?.Invoke(GameUtils.CellsToPositions(_objects[_selectedIndex].Item2));
                        _selectedIndex = -1;
                    }
                }
            });
        }

        dialogPanel.SetActive(true);
    }

    private void OnAcceptClicked()
    {

        if (_selectedIndex >= 0 && _selectedIndex < _objects.Count)
        {
            _selectedObject = _objects[_selectedIndex];

            if (dialogPanel != null)
                dialogPanel.SetActive(false);

            OnAccept?.Invoke(_objects[_selectedIndex]);
            OnShouldDehighlight?.Invoke(GameUtils.CellsToPositions(_objects[_selectedIndex].Item2));
        }
    }

    private void OnCancelClicked()
    {
        if (_selectedIndex != -1)
            OnShouldDehighlight?.Invoke(GameUtils.CellsToPositions(_objects[_selectedIndex].Item2));

        if (dialogPanel != null)
            dialogPanel.SetActive(false);

        OnReject?.Invoke();
    }

    public void ForceClose()
    {
        if (dialogPanel != null)
            dialogPanel.SetActive(false);

        OnReject?.Invoke();
    }
}
