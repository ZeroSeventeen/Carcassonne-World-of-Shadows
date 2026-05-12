using System;
using GameCore;
using System.Collections.Generic;
using UnityEngine;

public static class AssetsManager {

    private static List<Sprite> _cards;
    private static Sprite _emptyDeck;
    private static Dictionary<ChipColor, (Sprite, Sprite)> _chips;
    private static Sprite _inactiveChip;
    private static Dictionary<HighlighterType, (Sprite, Sprite)> _highlighters;
    private static Dictionary<ChipColor, Sprite> _exits;
    private static Dictionary<NineStatus, Sprite> _nineStatuses;

    private static string _landscape;

    public static string Landscape
    {
        get => _landscape;
    }

    public static Sprite EmptyDeck
    {
        get => _emptyDeck;
    }

    public static Sprite InactiveChip
    {
        get => _inactiveChip;
    }

    static AssetsManager()
    {
        Setup();
    }

    public static void Setup()
    {
        LoadLayout();

        // Загрузка всех ассетов
        _cards = new List<Sprite>();
        _chips = new Dictionary<ChipColor, (Sprite, Sprite)>();
        _highlighters = new Dictionary<HighlighterType, (Sprite, Sprite)>();
        _exits = new Dictionary<ChipColor, Sprite>();
        _nineStatuses = new Dictionary<NineStatus, Sprite>();

        for (int i = 1; i <= Card.MaxId; i++)
        {
            _cards.Add(Resources.Load<Sprite>(GetTilePath(i)));
        }

        _emptyDeck = Resources.Load<Sprite>($"Images/empty-deck");

        foreach (var color in (ChipColor[])Enum.GetValues(typeof(ChipColor)))
        {
            _chips.Add(color, 
                (Resources.Load<Sprite>(GetChipPath(color, false)), 
                Resources.Load<Sprite>(GetChipPath(color, true))
                )
             );
        }

        _inactiveChip = Resources.Load<Sprite>($"Images/Chips/chip_inactive");

        var specials = new HighlighterType[] { HighlighterType.Empty, HighlighterType.Selection, HighlighterType.Suitable };
        var colors = new HighlighterType[] { HighlighterType.Red, HighlighterType.Orange, HighlighterType.Yellow, HighlighterType.Green, HighlighterType.Lightblue, HighlighterType.Blue, HighlighterType.Purple};

        foreach (var type in specials)
        {
            var sprite = Resources.Load<Sprite>(GetHighlighterPath(type, HighlighterClass.Special));
            _highlighters.Add(type, (sprite, sprite));
        }

        foreach (var color in colors)
        {
            var full = Resources.Load<Sprite>(GetHighlighterPath(color, HighlighterClass.Full));
            var striped = Resources.Load<Sprite>(GetHighlighterPath(color, HighlighterClass.Striped));
            _highlighters.Add(color, (full, striped));
        }

        var chipColors = new ChipColor[] { ChipColor.Blue, ChipColor.Cyan, ChipColor.Green, ChipColor.Purple, ChipColor.Yellow };

        foreach (var color in chipColors)
        {
            var sprite = Resources.Load<Sprite>(GetExitPath(color));
            _exits.Add(color, sprite);
        }

        var nineStatuses = new NineStatus[] { NineStatus.InProcess, NineStatus.Ready, NineStatus.Rejected };

        foreach (var st in nineStatuses)
        {
            var sprite = Resources.Load<Sprite>(GetNineStatusPath(st));
            _nineStatuses.Add(st, sprite);
        }
    }

    public static Sprite GetTile(int id)
    {
        if (id <= 0 || id > _cards.Count)
            Debug.LogError($"[AssetsManager]: card id {id} out of range");

        return _cards[id - 1];
    }

    public static Sprite GetChip(ChipColor color, bool isField)
    {
        if (isField)
            return _chips[color].Item2;
        else
            return _chips[color].Item1;
    }

    public static Sprite GetHighlighter(HighlighterType type, HighlighterClass highlighterClass)
    {
        if (highlighterClass == HighlighterClass.Special || highlighterClass == HighlighterClass.Full)
            return _highlighters[type].Item1;
        else
            return _highlighters[type].Item2;
    }

    public static Sprite GetExitSprite(ChipColor color)
    {
        if (_exits.ContainsKey(color))
            return _exits[color];
        else
            return null;
    }


    public static Sprite GetNineStatus(NineStatus status)
    {
        if (_nineStatuses.ContainsKey(status))
            return _nineStatuses[status];
        else
            return null;
    }

    private static void LoadLayout()
    {
        TextAsset textAsset = Resources.Load<TextAsset>("landscape");
        _landscape = textAsset.text;
    }

    private static string GetChipPath(ChipColor color, bool isField)
    {
        string colorCode;

        switch (color)
        {
            case ChipColor.Blue:
                colorCode = "blue";
                break;
            case ChipColor.Cyan:
                colorCode = "cyan";
                break;
            case ChipColor.Purple:
                colorCode = "purple";
                break;
            case ChipColor.Green:
                colorCode = "green";
                break;
            case ChipColor.Yellow:
                colorCode = "yellow";
                break;
            case ChipColor.Orange:
                colorCode = "orange";
                break;
            case ChipColor.Red:
                colorCode = "red";
                break;
            default:
                colorCode = "yellow";
                break;
        }

        return isField ? $"Images/Chips/chip_{colorCode}_laying" : $"Images/Chips/chip_{colorCode}_standing";
    }

    private static string GetTilePath(int id)
    {
        return $"Images/Tile-{id}";
    }

    private static string GetHighlighterPath(HighlighterType type, HighlighterClass highlighterClass)
    {
        if (highlighterClass == HighlighterClass.Special)
            return $"Images/UI-elements/highlighter_{HighlighterTypeToString(type)}";
        else
            return $"Images/UI-elements/highlighter_{HighlighterClassToString(highlighterClass)}_{HighlighterTypeToString(type)}";
    }

    private static string HighlighterTypeToString(HighlighterType type)
    {
        switch (type)
        {
            case HighlighterType.Empty:
                return "";
            case HighlighterType.Selection:
                return "red";
            case HighlighterType.Suitable:
                return "ok";
            case HighlighterType.Red:
                return "red";
            case HighlighterType.Orange:
                return "orange";
            case HighlighterType.Yellow:
                return "yellow";
            case HighlighterType.Green:
                return "green";
            case HighlighterType.Lightblue:
                return "lightblue";
            case HighlighterType.Blue:
                return "blue";
            case HighlighterType.Purple:
                return "purple";
            case HighlighterType.All:
                return "all";
            default:
                return "";
        }
    }

    private static string HighlighterClassToString(HighlighterClass highlighterClass)
    {
        switch (highlighterClass)
        {
            case HighlighterClass.Full:
                return "full";
            case HighlighterClass.Striped:
                return "striped";
            default:
                return "";
        }
    }

    private static string GetExitPath(ChipColor color)
    {
        string colorCode;

        switch (color)
        {
            case ChipColor.Blue:
                colorCode = "blue";
                break;
            case ChipColor.Cyan:
                colorCode = "cyan";
                break;
            case ChipColor.Purple:
                colorCode = "purple";
                break;
            case ChipColor.Green:
                colorCode = "green";
                break;
            case ChipColor.Yellow:
                colorCode = "yellow";
                break;
            case ChipColor.Orange:
                colorCode = "orange";
                break;
            case ChipColor.Red:
                colorCode = "red";
                break;
            default:
                colorCode = "yellow";
                break;
        }

        return $"Images/UI-elements/exit-{colorCode}-full";
    }

    public static Sprite GetImage(int n)
    {
        Sprite a;

        switch(n)
        {
            case 1:
                a = GetHighlighter(HighlighterType.Red, HighlighterClass.Striped);
                break;

            case 2:
                a = GetHighlighter(HighlighterType.Orange, HighlighterClass.Striped);
                break;

            case 3:
                a = GetHighlighter(HighlighterType.Yellow, HighlighterClass.Striped);
                break;

            case 4:
                a = GetHighlighter(HighlighterType.Green, HighlighterClass.Striped);
                break;

            case 5:
                a = GetHighlighter(HighlighterType.Lightblue, HighlighterClass.Striped);
                break;

            case 6:
                a = GetHighlighter(HighlighterType.Blue, HighlighterClass.Striped);
                break;

            case 7:
                a = GetHighlighter(HighlighterType.Purple, HighlighterClass.Striped);
                break;

            case 8:
                a = GetExitSprite(ChipColor.Blue);
                break;

            case 9:
                a = GetExitSprite(ChipColor.Purple);
                break;

            default:
                a = GetExitSprite(ChipColor.Green);
                break;
        }

        return a;
    }

    private static string GetNineStatusPath(NineStatus status)
    {
        string statusCode;

        switch (status)
        {
            case NineStatus.InProcess:
                statusCode = "in-process";
                break;
            case NineStatus.Ready:
                statusCode = "ready";
                break;
            case NineStatus.Rejected:
                statusCode = "rejected";
                break;
            default:
                statusCode = "in-process";
                break;
        }

        return $"Images/UI-elements/nine-status_{statusCode}";
    }
}
