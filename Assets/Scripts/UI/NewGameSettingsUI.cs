using GameCore;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewGameSettingsUI : MonoBehaviour
{
    [Header("Player row settings")]
    public PlayerRowUI playerRowPrefab;
    public Transform playersContainer;
    public RectTransform playersBlock;

    [Header("Buttons")]
    public Button addPlayerButton;
    public Button confirmButton;

    [Header("Chip Sprites")]
    public Sprite blueChip;
    public Sprite greenChip;
    public Sprite cyanChip;
    public Sprite purpleChip;
    public Sprite yellowChip;

    [Header("Random rate")]
    public GameObject randomRateUI;
    public SliderValueDisplay randomRateSlider;

    [Header("Network settings")]
    public InputField addressInput;
    public TMP_Dropdown networkModeDropdown;

    [Header("Game mode")]
    public TMP_Dropdown gameModeDropdown;

    [Header("Network error dialog")]
    public DisconnectDialog disconnectDialog;

    public Button continueButton;

    [Header("Network component")]
    public NewGameSettingsNetwork network;

    private readonly List<PlayerRowUI> _playerRows = new();

    private const int MinPlayers = 1;
    private const int MaxPlayers = 5;

    private ChipColor[] _chipOrder =
    {
        ChipColor.Blue,
        ChipColor.Green,
        ChipColor.Cyan,
        ChipColor.Purple,
        ChipColor.Yellow
    };

    private bool[] _isColorOccupied =
    {
        false,
        false,
        false,
        false,
        false
    };

    private List<TMP_Dropdown.OptionData> _originalNetworkOptions;
    private int _spectatorIndexInOriginal = -1;

    private void Start()
    {
        if (disconnectDialog != null)
        {
            disconnectDialog.gameObject.SetActive(true);
            disconnectDialog.ShowIfNeeded();
        }

        for (int i = 0; i < MinPlayers; i++)
        {
            AddPlayerRow();
        }

        UpdateButtonsState();

        addPlayerButton.onClick.AddListener(OnAddPlayerClicked);
        confirmButton.onClick.AddListener(OnConfirmClicked);

        if (networkModeDropdown != null)
        {
            networkModeDropdown.onValueChanged.AddListener(OnNetworkModeChanged);

            _originalNetworkOptions = new List<TMP_Dropdown.OptionData>(networkModeDropdown.options);
            _spectatorIndexInOriginal = (int)NetworkMode.Spectator;
        }

        if (gameModeDropdown != null)
        {
            gameModeDropdown.onValueChanged.AddListener(OnGameModeChanged);
        }

        UpdateUIVisibility();
    }

    private void OnAddPlayerClicked()
    {
        if (_playerRows.Count >= MaxPlayers)
            return;

        AddPlayerRow();
        UpdateButtonsState();
    }

    private void AddPlayerRow()
    {
        var row = Instantiate(playerRowPrefab, playersContainer);
        int index = _playerRows.Count + 1;

        row.SetIndex(index);

        var color = GetFirstFreeColor();
        row.chipColor = color;
        row.chipImage.sprite = GetChipSprite(color);

        row.removeButton.onClick.AddListener(() => OnRemoveRowClicked(row));

        _playerRows.Add(row);
        RebuildLayout();
    }

    private ChipColor GetFirstFreeColor()
    {
        for (int i = 0; i < MaxPlayers; i++)
        {
            if (!_isColorOccupied[i])
            {
                _isColorOccupied[i] = true;
                return _chipOrder[i];
            }
        }

        return _chipOrder[0];
    }

    private void OnRemoveRowClicked(PlayerRowUI row)
    {
        if (_playerRows.Count <= MinPlayers)
            return;

        StartCoroutine(RemoveRowCoroutine(row));
    }

    private IEnumerator RemoveRowCoroutine(PlayerRowUI row)
    {
        _playerRows.Remove(row);
        Destroy(row.gameObject);

        for (int i = 0; i < MaxPlayers; i++)
        {
            if (row.chipColor == _chipOrder[i])
            {
                _isColorOccupied[i] = false;
                break;
            }
        }

        yield return new WaitForEndOfFrame();

        for (int i = 0; i < _playerRows.Count; i++)
        {
            _playerRows[i].SetIndex(i + 1);
        }

        UpdateButtonsState();
        RebuildLayout();
    }

    private void UpdateButtonsState()
    {
        bool canRemove = _playerRows.Count > MinPlayers;
        foreach (var row in _playerRows)
        {
            row.removeButton.interactable = canRemove;
        }

        addPlayerButton.gameObject.SetActive(_playerRows.Count < MaxPlayers);
    }

    private Sprite GetChipSprite(ChipColor color)
    {
        return color switch
        {
            ChipColor.Blue => blueChip,
            ChipColor.Green => greenChip,
            ChipColor.Cyan => cyanChip,
            ChipColor.Purple => purpleChip,
            ChipColor.Yellow => yellowChip,
            _ => null
        };
    }

    private void OnConfirmClicked()
    {
        SavePlayers();
        EnterMode();
    }

    private void SavePlayers()
    {
        var mode = (NetworkMode)networkModeDropdown.value;

        if (mode == NetworkMode.Spectator)
        {
            PlayersConfigHolder.Players = new List<PlayerCreationData>();
            LocalPlayerCountHolder.LocalPlayersCount = 0;
            return;
        }

        var playersData = new List<PlayerCreationData>();
        foreach (var row in _playerRows)
        {
            var name = row.GetPlayerName();
            var color = row.chipColor;
            playersData.Add(new PlayerCreationData(name, color, 0));
        }

        PlayersConfigHolder.Players = playersData;
        LocalPlayerCountHolder.LocalPlayersCount = playersData.Count;
    }

    private void RebuildLayout()
    {
        if (playersBlock != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(playersBlock);
        }
    }

    private void OnDestroy()
    {
        if (networkModeDropdown != null)
            networkModeDropdown.onValueChanged.RemoveListener(OnNetworkModeChanged);

        if (confirmButton != null)
            confirmButton.onClick.RemoveListener(OnConfirmClicked);

        if (gameModeDropdown != null)
            gameModeDropdown.onValueChanged.RemoveListener(OnGameModeChanged);
    }

    private void OnNetworkModeChanged(int index)
    {
        UpdateUIVisibility();
    }

    private void UpdateUIVisibility()
    {
        var netMode = (NetworkMode)networkModeDropdown.value;
        var gameMode = (GameMode)gameModeDropdown.value;
        bool needIp = (netMode == NetworkMode.JoinLobby || netMode == NetworkMode.Spectator);
        
        if (addressInput != null)
            addressInput.gameObject.SetActive(needIp);

        bool showRandomRate = (gameMode == GameMode.Nine) && (netMode == NetworkMode.Local || netMode == NetworkMode.CreateLobby);

        if (randomRateUI != null)
            randomRateUI.SetActive(showRandomRate);

        bool hideGameMode = (netMode == NetworkMode.JoinLobby || netMode == NetworkMode.Spectator);
        if (gameModeDropdown != null)
            gameModeDropdown.gameObject.SetActive(!hideGameMode);

        UpdatePlayersUIForMode(netMode);
    }

    private void EnterMode()
    {
        var gameMode = (GameMode)gameModeDropdown.value;
        var netMode = (NetworkMode)networkModeDropdown.value;
        string address = "localhost";
        int randomRate = randomRateSlider.GetValue();

        if (addressInput != null && !string.IsNullOrWhiteSpace(addressInput.text))
            address = addressInput.text.Trim();

        network.EnterMode(gameMode, netMode, address, randomRate);
    }

    private void ClearAllPlayerRows()
    {
        foreach (var row in _playerRows)
        {
            if (row != null)
                Destroy(row.gameObject);
        }

        _playerRows.Clear();

        for (int i = 0; i < _isColorOccupied.Length; i++)
            _isColorOccupied[i] = false;

        RebuildLayout();
    }

    private void UpdatePlayersUIForMode(NetworkMode mode)
    {
        switch (mode)
        {
            case NetworkMode.Spectator:
                ClearAllPlayerRows();
                addPlayerButton.gameObject.SetActive(false);
                confirmButton.interactable = true;
                break;

            default:
                if (_playerRows.Count == 0)
                {
                    AddPlayerRow();
                }
                addPlayerButton.gameObject.SetActive(_playerRows.Count < MaxPlayers);
                UpdateButtonsState();
                break;
        }
    }

    private void OnGameModeChanged(int index)
    {
        UpdateNetworkOptionsForGameMode();
        UpdateUIVisibility();
    }

    private void UpdateNetworkOptionsForGameMode()
    {
        if (networkModeDropdown == null || _originalNetworkOptions == null)
            return;

        var gameMode = (GameMode)gameModeDropdown.value;
        var newOptions = new List<TMP_Dropdown.OptionData>(_originalNetworkOptions);

        if (gameMode == GameMode.Nine)
        {
            if (_spectatorIndexInOriginal >= 0 && _spectatorIndexInOriginal < newOptions.Count)
            {
                newOptions.RemoveAt(_spectatorIndexInOriginal);
            }
        }

        var currentMode = (NetworkMode)networkModeDropdown.value;
        networkModeDropdown.options = newOptions;
        networkModeDropdown.RefreshShownValue();

        int newIndex = (int)currentMode;

        if (gameMode == GameMode.Nine && currentMode == NetworkMode.Spectator)
        {
            newIndex = (int)NetworkMode.Local;
        }

        if (newIndex < 0 || newIndex >= networkModeDropdown.options.Count)
            newIndex = 0;

        networkModeDropdown.value = newIndex;
        networkModeDropdown.RefreshShownValue();
    }
}

public enum NetworkMode
{
    Local = 0,
    CreateLobby = 1,
    JoinLobby = 2,
    Spectator = 3
}

public enum GameMode
{
    Classic = 0,
    Nine = 1
}