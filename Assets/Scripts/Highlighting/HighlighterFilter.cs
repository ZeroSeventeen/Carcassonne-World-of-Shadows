using System.Collections.Generic;
using System.Linq;
using GameCore;

public class HighlighterFilter
{
    private Dictionary<MockPlayer, bool> _isHLAllawed;
    private Dictionary<Position, (HighlighterModel, int)> _highlighting;
    private IEnumerable<MockPlayer> _players;
    private HighlighterManager _highlighterManager;

    public HighlighterFilter(HighlighterManager hlManager, IEnumerable<MockPlayer> players)
    {
        _highlighterManager = hlManager;

        _isHLAllawed = new Dictionary<MockPlayer, bool>();
        _highlighting = new Dictionary<Position, (HighlighterModel, int)>();

        foreach (var player in players)
            _isHLAllawed.Add(player, false);

        _players = players;
    }

    public void UpdateHighlighting(IEnumerable<Position> positions, HighlighterModel hl, int objId)
    {
        foreach (var pos in positions)
        {
            if (_highlighting.ContainsKey(pos))
                _highlighting[pos] = (hl, objId);
            else
                _highlighting.Add(pos, (hl, objId));

            HighlightLocal(positions, hl);
        }
    }

    public void AllowPlayer(int id)
    {
        foreach (var p in _players)
        {
            if (p.Id == id)
            {
                _isHLAllawed[p] = true;
                break;
            }
        }

        _highlighterManager.ClearSmall();
        Highlight(id);
    }

    public void AllowAll()
    {
        foreach (var p in _players)
        {
            _isHLAllawed[p] = true;
        }

        _highlighterManager.ClearSmall();
        Highlight();
    }

    public void ForbidPlayer(int id)
    {
        foreach (var p in _players)
        {
            if (p.Id == id)
            {
                _isHLAllawed[p] = false;
                break;
            }
        }

        _highlighterManager.ClearSmall();
    }

    public void ForbidAll()
    {
        foreach (var player in _players)
        {
            _isHLAllawed[player] = false;
        }

        _highlighterManager.ClearSmall();
    }

    private HighlighterModel Filter(HighlighterModel fullModel)
    {
        if (fullModel is SharedHighlighterModel)
        {
            // Отфильтровать из её цветов в отдельный список только разрешённые. На их основании создать модель
            var allowed = new List<HighlighterType>();

            foreach (var type in (fullModel as SharedHighlighterModel).OwnerTypes)
            {
                if (_isHLAllawed[PlayerWithColor(GameUtils.HighlighterToChipColor(type))])
                    allowed.Add(type);
            }

            if (allowed.Count == 0)
                return new HighlighterModel(HighlighterType.Empty, HighlighterClass.Special);
            else if (allowed.Count == 1)
                return new HighlighterModel(allowed[0], HighlighterClass.Striped);
            else
                return fullModel;
        }
        else
        {
            if (fullModel.Type == HighlighterType.Empty || !_isHLAllawed[PlayerWithColor(GameUtils.HighlighterToChipColor(fullModel.Type))])
                return new HighlighterModel(HighlighterType.Empty, HighlighterClass.Special);
            else
                return fullModel;
        }
    }

    private void Highlight()
    {
        var byObject = _highlighting.GroupBy(
            kvp => kvp.Value.Item2,
            kvp => kvp
        );

        foreach (var obj in byObject)
        {
            HighlighterModel hl = obj.First().Value.Item1;
            HighlightLocal(obj.Select(kvp => kvp.Key), hl);
        }
    }

    private void Highlight(int id)
    {
        var player = PlayerWithId(id);
        var positions = new List<Position>();

        foreach (var kvp in _highlighting)
        {
            if (kvp.Value.Item1.HasOwner(GameUtils.ChipColorToHighlighterColor(player.Color)))
                positions.Add(kvp.Key);
        }

        HighlightLocal(positions);
    }

    private void HighlightLocal(IEnumerable<Position> positions, HighlighterModel model)
    {
        _highlighterManager.HighlightSmall(positions, Filter(model));
    }

    private void HighlightLocal(IEnumerable<Position> positions)
    {
        var byObject = _highlighting.Where(kvp => positions.Contains(kvp.Key)).GroupBy(
            kvp => kvp.Value.Item2,
            kvp => kvp
        );

        foreach (var obj in byObject)
        {
            HighlighterModel hl = obj.First().Value.Item1;

            HighlightLocal(obj.Select(kvp => kvp.Key), hl);
        }
    }

    private MockPlayer PlayerWithId(int id)
    {
        foreach (var player in _isHLAllawed.Keys)
        {
            if (player.Id == id)
                return player;
        }

        return null;
    }

    private MockPlayer PlayerWithColor(ChipColor color)
    {
        foreach (var player in _isHLAllawed.Keys)
        {
            if (player.Color == color)
                return player;
        }

        return null;
    }

    public void HandleRestart()
    {
        _isHLAllawed = new Dictionary<MockPlayer, bool>();
        _highlighting = new Dictionary<Position, (HighlighterModel, int)>();

        foreach (var player in _players)
            _isHLAllawed.Add(player, false);
    }
}
