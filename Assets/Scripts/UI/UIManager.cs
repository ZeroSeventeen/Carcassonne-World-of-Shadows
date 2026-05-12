using System;
using GameCore;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    private HighlighterFilter _filter;
    private int _currentHighlightedPlayer = -1;
    private int _currentPlayerId = -1;
    private bool _allHighlighted = false;
    private int _deviceId;
    private int _activeDeviceId;

    public Tilemap board;
    
    public Image cardPreview;
    public Button rotationButton;
    public TextMeshProUGUI currentPlayerText;
    public SelectObjectDialog selectObjectDialog;
    public ResultsDialog resultsDialog;
    public StatisticsPanel statisticsPanel;
    public RemovePlayerPanel removePlayerPanel;
    public Button logButton;
    public Button cardsButton;
    public Button exitButton;
    public Button showButton;
    public Button highlightButton;
    public CardsCount cardsCount;
    public LogPanel logPanel;

    public HighlighterManager highlighterManager;
    public ChipObjectsManager _chipsManager;

    public Sprite emptyDeckSprite;
    public Sprite firstPreviewSprite;

    private int _accumulatedRotation = 0;
    private float _rotationStep = -90f;
    private int _rotationStage = 0;

    private bool _shouldHighlightSuitable = false;

    public event Action OnRotateCard;
    public event Action<Position> OnTryEmplaceCard;
    public event Action<string, IEnumerable<Cell>> OnSelectObject;
    public event Action OnShouldRestart;
    public event Action OnShouldReturnToMenu;
    public event Action<bool> OnHighlightAll;
    public event Action<int> OnHighlightPlayer;
    public event Action<int> OnRefreshHighlightingForPlayer;
    public event Action<int> OnChangeHighlightedPlayer;
    public event Action OnTurnFinished;
    public event Action<string> OnCheckCanReturnChip;
    public event Action OnActivateSuitableHighlighting;
    public event Action<int> OnShouldRemovePlayer;
    public event Action OnAllLocalPlayersRemoved;
    public event Action<int, bool> OnTrySetDemiSpectator;
    public event Action OnExit;

    public int DeviceId
    {
        get => _deviceId;
        set => _deviceId = value;
    }

    private void Awake()
    {
        OnChangeHighlightedPlayer += ChangeHighlightedPlayer;
        OnRefreshHighlightingForPlayer += highlighterManager.RefreshHighlighting;

        rotationButton.onClick.AddListener(AddRotation);
        selectObjectDialog.OnAccept += SendSelectedObject;
        selectObjectDialog.OnShouldHighlight += HighlightSelection;
        selectObjectDialog.OnShouldDehighlight += DehighlightObject;
        selectObjectDialog.OnReject += FinishTurn;

        resultsDialog.OnShouldRestart += SendShouldRestart;
        resultsDialog.OnShouldReturn += ToMenu;

        cardsButton.onClick.AddListener(cardsCount.ChangeActive);
        logButton.onClick.AddListener(logPanel.ChangeActive);
        highlightButton.onClick.AddListener(HandleOnHighlightAllClicked);

        exitButton.onClick.AddListener(Exit);
        showButton.onClick.AddListener(ShowButtonOnClick);
    }

    void Start()
    {
        LoadBasicSprites();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                // Клик по элементу UI
            }
            else
            {
                if (selectObjectDialog.isActiveAndEnabled)
                    return;

                if (_deviceId != _activeDeviceId)
                {
                    return;
                }

                Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector3Int cellPos = board.WorldToCell(worldPos);

                OnTryEmplaceCard?.Invoke(new Position(cellPos.x, cellPos.y));
            }
        }
    }

    public void ChangeNextCard(int id)
    {
        ChangePreview(AssetsManager.GetTile(id));
    }

    public void EmplaceTile(int id, Position position, int rotationStage)
    {
        var tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = AssetsManager.GetTile(id);
        var pos = new Vector3Int(position.X, position.Y, position.Z); 

        board.SetTile(pos, tile);
        board.SetTileFlags(pos, TileFlags.None);
        Matrix4x4 m = Matrix4x4.TRS(
            Vector3.zero,
            Quaternion.Euler(0, 0, rotationStage * _rotationStep),
            Vector3.one
        );
        board.SetTransformMatrix(pos, m);
        board.RefreshTile(pos);

        _rotationStage = 0;
    }

    public void SelectFromObjects(List<(string, IEnumerable<Cell>)> freeObjects)
    {
        if (_activeDeviceId != DeviceId || freeObjects.Count == 0)
            return;

        selectObjectDialog.OpenDialog(freeObjects);
    }

    public void RegisterLog(string log)
    {
        AddLog(log);
    }

    public void ChangeActiveCardsCount(string newStatistics)
    {
        cardsCount.UpdateText(newStatistics);
    }

    public void EmplaceChip(string chipId, Cell position, bool field = false)
    {
        GameUtils.SplitId(chipId, out int playerId, out int cId);
        var worldPosition = highlighterManager.GetWorldPositionForCell(position);
        _chipsManager.EmplaceChip(playerId, cId, worldPosition, field);
    }

    public void PlayerScoreChanged(int id, int newScore)
    {
        statisticsPanel.ChangeScore(id, newScore);
    }

    public void PlayerFreeChipsNumberChanged(int id, int newChipsNumber)
    {
        statisticsPanel.ChangeChipsNumber(id, newChipsNumber);
    }

    public void CurrentPlayerChanged(int id, int deviceId)
    {
        statisticsPanel.ResetActivePlayer(_chipsManager.GetPlayer(id));
        _activeDeviceId = deviceId;
        _currentPlayerId = id;

        rotationButton.interactable = _activeDeviceId == DeviceId;
    }

    public void FinishGame(Dictionary<int, (string, int)> results)
    {
        ChangePreview(emptyDeckSprite);

        if (results.Count == 0)
        {
            ToMenu();
        }
        else
        {
            ShowResultsDialog(results);
        }
    }

    public void RestartGame()
    {
        logPanel.HandleRestart();
        board.ClearAllTiles();
    }

    public void HighlightBig(IEnumerable<Position> positions, HighlighterModel hl)
    {
        if (hl.Type == HighlighterType.Suitable && !_shouldHighlightSuitable)
            return;

        highlighterManager.HighlightBig(positions, hl);
    }

    public void ChangePreview(Sprite newImage)
    {
        cardPreview.transform.rotation = Quaternion.Euler(0, 0, 0);
        cardPreview.sprite = newImage;
        _accumulatedRotation = 0;
    }

    private void RotatePreview()
    {
        cardPreview.transform.Rotate(0, 0, _rotationStep);
    }

    private void LoadBasicSprites()
    {
        emptyDeckSprite = AssetsManager.EmptyDeck;
        firstPreviewSprite = AssetsManager.GetTile(1);
    }

    private void HighlightSelection(IEnumerable<Position> objPositions)
    {
        highlighterManager.HighlightSmall(objPositions, new HighlighterModel(HighlighterType.Selection, HighlighterClass.Special));
    }

    private void DehighlightObject(IEnumerable<Position> objPositions)
    {
        if (!highlighterManager.IsSelected(objPositions.ToList()[0]))
            return;

        highlighterManager.HighlightSmall(objPositions, new HighlighterModel(HighlighterType.Empty, HighlighterClass.Special));
    }

    public void AddRotation()
    {
        _accumulatedRotation = (_accumulatedRotation + 1) % 4;
        RotatePreview();
        _rotationStage = (_rotationStage + 1) % 4;
        OnRotateCard?.Invoke();
    }

    public void SendSelectedObject((string, IEnumerable<Cell>) objectData)
    {
        OnSelectObject?.Invoke(objectData.Item1, objectData.Item2);
    }

    public void FinishTurn()
    {
        OnTurnFinished?.Invoke();
    }
    

    public void ReturnChip(string chipId)
    {
        GameUtils.SplitId(chipId, out int playerId, out int cId);

        _chipsManager.ReturnChip(playerId, cId);
    }

    private void SendShouldRestart()
    {
        OnShouldRestart?.Invoke();
    }

    public void ShowResultsDialog(Dictionary<int, (string, int)> results)
    {
        resultsDialog.OpenDialog(results);
    }

    public void SetupStatisticsPanel(IEnumerable<MockPlayer> players)
    {
        statisticsPanel.Setup(players, OnChangeHighlightedPlayer);
    }

    public void SetupExitPanel(List<MockPlayer> players)
    {
        removePlayerPanel.Setup(players);
        removePlayerPanel.OnRemovePlayerWithId += ShouldRemovePlayer;
        removePlayerPanel.OnSetDemiSpectatorForId += TrySetDemiSpectator;
    }

    public void SetupPanels()
    {
        SetupStatisticsPanel(_chipsManager.Players);
        SetupExitPanel(_chipsManager.GetPlayersByDeviceId(DeviceId));
    }

    public void AddLog(string log)
    {
        var logParts = log.Split('=', StringSplitOptions.RemoveEmptyEntries);

        if (logParts.Length == 1)
        {
            logPanel.AddLog(log);
        } 
        else if (logParts.Length > 1)
        {
            int id = int.Parse(logParts[1]);
            Sprite tileImage = AssetsManager.GetTile(id);
            logPanel.AddLog(logParts[0], tileImage);
        }

        
    }

    public void HandleOnHighlightAllClicked()
    {
        _currentHighlightedPlayer = -1;

        if (_allHighlighted)
        {
            _allHighlighted = false;
            _filter.ForbidAll();
        }
        else
        {
            _allHighlighted = true;
            _filter.AllowAll();
        }
    }

    private void ShowButtonOnClick()
    {
        _shouldHighlightSuitable = !_shouldHighlightSuitable;

        if (_shouldHighlightSuitable)
            OnActivateSuitableHighlighting?.Invoke();
        else
            highlighterManager.ClearBig();
    }

    private void Exit()
    {
        ExitHandler.Exit();
    }

    private void ToMenu()
    {
        OnExit?.Invoke();
        ExitHandler.ToMenu();
    }

    public void SetFilter(HighlighterFilter filter)
    {
        _filter = filter;
    }

    private void ChangeHighlightedPlayer(int id)
    {
        if (_allHighlighted)
        {
            _filter.ForbidAll();
            _allHighlighted = false;
        }

        if (_currentHighlightedPlayer >= 0)
            _filter.ForbidPlayer(_currentHighlightedPlayer);

        if (_currentHighlightedPlayer == id)
        {
            _currentHighlightedPlayer = -1;
        }
        else
        {
            _filter.AllowPlayer(id);
            _currentHighlightedPlayer = id;
        }
    }

    public void RemovePlayer(int id)
    {
        var player = _chipsManager.GetPlayer(id);

        if (player == null)
            return;

        if (player.DeviceId == DeviceId)
            removePlayerPanel.RemoveButton(id);

        statisticsPanel.RemovePlayerRecord(player);
        _chipsManager.RemovePlayer(id);

        if (_chipsManager.GetPlayersByDeviceId(DeviceId).Count == 0)
        {
            ExitHandler.Exit();
        }
    }

    public void ShouldRemovePlayer(int id)
    {
        if (_currentPlayerId == id)
            selectObjectDialog.ForceClose();

        OnShouldRemovePlayer?.Invoke(id);
    }

    private void TrySetDemiSpectator(int id, bool value)
    {
        OnTrySetDemiSpectator?.Invoke(id, value);
    }

    public void SetDemiSpectator(int id, bool isDemiSpectator)
    {
        var player = _chipsManager.GetPlayer(id);

        if (player == null)
            return;

        statisticsPanel.SetDemiSpectator(player, isDemiSpectator);
    }

    public void HandleGameRestarted()
    {
        board.ClearAllTiles();

        if (resultsDialog.isActiveAndEnabled)
            resultsDialog.Hide();

        _currentHighlightedPlayer = -1;
        _allHighlighted = false;
    }
}
