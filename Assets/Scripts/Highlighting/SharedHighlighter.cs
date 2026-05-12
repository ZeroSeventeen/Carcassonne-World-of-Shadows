using GameCore;
using System.Collections.Generic;
using UnityEngine;

public class SharedHighlighter : Highlighter
{
    private SharedHighlighterModel _model;
    private Dictionary<HighlighterType, Sprite> _sprites;

    public SharedHighlighter(SharedHighlighterModel model) : base(model)
    {
        _model = model;
        LoadSprites();
    }

    public void ChangeColor()
    {
        _model.ChangeColor();
        var currentColor = _model.CurrentColor;

        sprite = _sprites[currentColor];
    }

    private void LoadSprites()
    {
        _sprites = new Dictionary<HighlighterType, Sprite>();

        foreach (var type in _model.OwnerTypes)
            _sprites.Add(type, AssetsManager.GetHighlighter(type, HighlighterClass.Striped));
    }
}
