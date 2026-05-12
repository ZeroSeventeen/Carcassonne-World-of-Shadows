using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManagerNine : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LocalPlayerManager _playerManager;
    [SerializeField] private CardsController _cardsController;
    [SerializeField] private Button _exitButton;
    [SerializeField] private Text _scoreText;
    [SerializeField] private Button _readyButton;
    [SerializeField] private ResultsDialog resultsDialog;
    [SerializeField] private StatisticsPanelNine statisticsPanel;
    [SerializeField] private RemovePlayerPanel removePlayerPanel;
    [SerializeField] private GameObject endgamePanel;
    [SerializeField] private ErrorDialog errorDialog;

    public event Action<Dictionary<GameCore.Position, (int, int)>, int> OnCheckLayout;

    public event Action OnShouldRestart;
    public event Action OnShouldReturnToMenu;

    public event Action<int> OnShouldRemovePlayer;
    public event Action OnAllLocalPlayersRemoved;
    public event Action<int, bool> OnTrySetDemiSpectator;

    private readonly Dictionary<int, int[]> _cardsByPlayerId = new();
    private int _currentPlayerId;

    private void Awake()
    {
        if (_playerManager == null)
            _playerManager = FindObjectOfType<LocalPlayerManager>();

        if (_cardsController == null)
            _cardsController = FindObjectOfType<CardsController>();

        _readyButton.onClick.AddListener(CheckLayout);
        _exitButton.onClick.AddListener(Exit);

        resultsDialog.OnShouldRestart += SendShouldRestart;
        resultsDialog.OnShouldReturn += ToMenu;

        errorDialog.Hide();
    }

    private void Start()
    {
        endgamePanel.SetActive(false);
    }

    public void SetupCards()
    {
        _currentPlayerId = _playerManager.CurrentPlayerId;

        if (!_cardsByPlayerId.TryGetValue(_currentPlayerId, out int[] cardsForPlayer) || cardsForPlayer == null)
        {
            return;
        }

        if (_cardsController == null)
        {
            return;
        }

        _cardsController.InitCards(cardsForPlayer);
    }

    public void SetCardsForPlayer(int playerId, int[] cardsId)
    {
        if (cardsId == null)
        {
            _cardsByPlayerId[playerId] = Array.Empty<int>();
            return;
        }

        _cardsByPlayerId[playerId] = cardsId;
    }

    public void CheckLayout()
    {
        if (_cardsController == null)
        {
            return;
        }

        var cardsOnField = _cardsController.GetCardsOnField();
        var layout = new Dictionary<GameCore.Position, (int cardId, int rotation)>();

        foreach (var card in cardsOnField)
        {
            var pos = GridToGameCorePosition(card.gridPos);

            if (!layout.ContainsKey(pos))
                layout[pos] = (card.cardId, card.rotation);
        }

        OnCheckLayout?.Invoke(layout, _currentPlayerId);
    }

    public void SetScore(int playerId, int score)
    {
        if (_scoreText == null)
        {
            return;
        }

        statisticsPanel.ChangeScore(playerId, score);
    }

    public void SetStatus(int playerId, NineStatus status)
    {
        statisticsPanel.ChangeStatus(playerId, status);
    }

    public void ShowError(string message)
    {
        errorDialog.Show(message);
    }

    private GameCore.Position GridToGameCorePosition(Vector2Int gridPos)
    {
        return new GameCore.Position(gridPos.x, gridPos.y);
    }

    public void ResetSceneForPlayer(int id)
    {
        if (_playerManager.AllFinished || id < 0)
            return;

        statisticsPanel.ResetActivePlayer(_playerManager.GetPlayer(id));

        _currentPlayerId = id;

        if (!_cardsByPlayerId.TryGetValue(_currentPlayerId, out int[] cardsForPlayer) || cardsForPlayer == null)
        {
            return;
        }

        if (_cardsController == null)
        {
            return;
        }

        _cardsController.ResetForNextPlayer(cardsForPlayer);
    }

    public void ShowEndgame()
    {
        endgamePanel.SetActive(true);
    }

    public void ShowResults(Dictionary<int, (string, int)> results)
    {
        if (results.Count == 0)
        {
            ToMenu();
        }
        else
        {
            resultsDialog.OpenDialog(results);
        }
    }

    private void SendShouldRestart()
    {
        OnShouldRestart?.Invoke();
    }

    public void SetupStatisticsPanel(IEnumerable<MockPlayer> players)
    {
        statisticsPanel.Setup(players);
    }

    public void SetupExitPanel(List<MockPlayer> players)
    {
        removePlayerPanel.Setup(players);
        removePlayerPanel.OnRemovePlayerWithId += ShouldRemovePlayer;
        removePlayerPanel.OnSetDemiSpectatorForId += TrySetDemiSpectator;
    }

    public void SetupPanels(int devId)
    {
        SetupStatisticsPanel(_playerManager.Players);
        SetupExitPanel(_playerManager.GetPlayersByDeviceId(devId));
    }

    public void RemovePlayer(int id)
    {
        var player = _playerManager.GetPlayer(id);

        if (player == null)
            return;

        if (player.DeviceId == _playerManager.DeviceId)
            removePlayerPanel.RemoveButton(id);

        statisticsPanel.RemovePlayerRecord(player);
        _playerManager.RemovePlayer(id);

        if (_playerManager.GetPlayersByDeviceId(_playerManager.DeviceId).Count == 0)
        {
            ExitHandler.Exit();
        }
    }

    public void ShouldRemovePlayer(int id)
    {
        OnShouldRemovePlayer?.Invoke(id);
    }

    private void TrySetDemiSpectator(int id, bool value)
    {
        OnTrySetDemiSpectator?.Invoke(id, value);
    }

    public void SetDemiSpectator(int id, bool isDemiSpectator)
    {
        var player = _playerManager.GetPlayer(id);

        if (player == null)
            return;

        statisticsPanel.SetDemiSpectator(player, isDemiSpectator);
    }

    private void Exit()
    {
        ExitHandler.Exit();
    }

    public void ToMenu()
    {
        ExitHandler.ToMenu();
    }

    public void Restart()
    {
        if (resultsDialog.isActiveAndEnabled)
            resultsDialog.Hide();

        SetupPanels(_playerManager.DeviceId);
        endgamePanel.SetActive(false);
    }
}
