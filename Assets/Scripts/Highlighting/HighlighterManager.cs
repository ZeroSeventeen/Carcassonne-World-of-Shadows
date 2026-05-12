using GameCore;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class HighlighterManager : MonoBehaviour
{
    public Tilemap smallTilemap;
    public Tilemap bigTilemap;

    public float interval = 0.75f;
    private float timer;

    private Dictionary<HighlighterType, (Highlighter, Highlighter)> _highlighters;
    private bool _isHighlightedAll = false;
    private event Action OnSharedHighlightersTick;

    public event Action<int> OnChangeHighlightedPlayer;
    public event Action<int> OnRefreshHighlightingForPlayer;

    void Start()
    {
        CreateHighlighters();
    }

    void Update()
    {
        UpdateTimer();
    }

    private Highlighter ModelToHighlighter(HighlighterModel model)
    {
        if (model is SharedHighlighterModel)
        {
            var result = new SharedHighlighter(model as SharedHighlighterModel);
            OnSharedHighlightersTick += result.ChangeColor;
            return result;
        }

        if (model.Class == HighlighterClass.Special || model.Class == HighlighterClass.Full)
            return _highlighters[model.Type].Item1;
        else
            return _highlighters[model.Type].Item2;
    }

    public void HighlightSmall(IEnumerable<Position> positions, HighlighterModel model)
    {
        var highlighter = ModelToHighlighter(model);
        
        foreach (var pos in positions)
        {
            var vector = new Vector3Int(pos.X, pos.Y, pos.Z);
            var tile = smallTilemap.GetTile(vector);

            if (tile != null && tile is SharedHighlighter)
                OnSharedHighlightersTick -= (tile as SharedHighlighter).ChangeColor;

            smallTilemap.SetTile(new Vector3Int(pos.X, pos.Y, pos.Z), highlighter);
        }
    }

    public void HighlightBig(IEnumerable<Position> positions, HighlighterModel model)
    {
        var highlighter = ModelToHighlighter(model);

        foreach (var pos in positions)
        {
            bigTilemap.SetTile(new Vector3Int(pos.X, pos.Y, pos.Z), highlighter);
        }
    }

    private void CreateHighlighters()
    {
        _highlighters = new();

        Highlighter selection = new Highlighter(new HighlighterModel(HighlighterType.Selection, HighlighterClass.Special));
        selection.SetSprite();
        _highlighters.Add(HighlighterType.Selection, (selection, selection));

        Highlighter suitable = new Highlighter(new HighlighterModel(HighlighterType.Suitable, HighlighterClass.Special));
        suitable.SetSprite();
        _highlighters.Add(HighlighterType.Suitable, (suitable, suitable));

        _highlighters.Add(HighlighterType.Empty, (null, null));

        // "Полосатые" хайлайтеры для разных игроков
        ChipColor[] colors = { ChipColor.Red, ChipColor.Orange, ChipColor.Yellow, ChipColor.Green, ChipColor.Cyan, ChipColor.Blue, ChipColor.Purple };

        foreach (var color in colors)
        {
            var type = GameUtils.ChipColorToHighlighterColor(color);
            var full = new Highlighter(new HighlighterModel(type, HighlighterClass.Full));
            var striped = new Highlighter(new HighlighterModel(type, HighlighterClass.Striped));
            full.SetSprite();
            striped.SetSprite();
            _highlighters.Add(type, (full, striped));
        }
    }

    public Vector3 GetWorldPositionForCell(Cell cell)
    {
        int x, y;
        (x, y) = cell.AbsolutePosition;
        var worldPosition = smallTilemap.CellToWorld(new Vector3Int(x, y, 5));
        worldPosition += new Vector3(0, 0, 5);
        worldPosition += smallTilemap.cellSize / 2;

        return worldPosition;
    }

    public void RefreshHighlighting(int playerId)
    {
        OnRefreshHighlightingForPlayer?.Invoke(playerId);
    }

    public bool IsSelected(Position pos)
    {
        var tileOnPosition = smallTilemap.GetTile<Highlighter>(new Vector3Int(pos.X, pos.Y, pos.Z));

        if (tileOnPosition == null || tileOnPosition.Model.Type != HighlighterType.Selection)
            return false;
        else
            return true;
    }

    private void UpdateTimer()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer -= interval;

            OnSharedHighlightersTick?.Invoke();
            smallTilemap.RefreshAllTiles();
        }
    }

    public void ClearSmall()
    {
        OnSharedHighlightersTick = null;

        smallTilemap.ClearAllTiles();
    }

    public void ClearBig()
    {
        bigTilemap.ClearAllTiles();
    }

    public void HandleRestart()
    {
        ClearBig();
        ClearSmall();
    }
}
