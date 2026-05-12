using GameCore;
using UnityEngine.Tilemaps;

public class Highlighter : Tile
{
    private HighlighterModel _model;

    public HighlighterModel Model
    {
        get => _model;
    }

    public Highlighter(HighlighterModel model)
    {
        _model = model;
    }

    public void SetSprite()
    {
        sprite = AssetsManager.GetHighlighter(_model.Type, _model.Class);
    }
}
