using System.Collections.Generic;
using GameCore;
using System.Linq;
using System;

public static class NetworkDtoConverter
{
    public static HighlighterDto ToDto(HighlighterModel model)
    {
        return new HighlighterDto
        {
            Type = model.Type,
            Class = model.Class
        };
    }

    public static SharedHighlighterDto ToDto(SharedHighlighterModel model)
    {
        return new SharedHighlighterDto
        {
            OwnerTypes = model.OwnerTypes.ToArray(),
            Class = model.Class
        };
    }

    public static HighlighterModel FromDto(HighlighterDto dto)
    {
        return new HighlighterModel(dto.Type, dto.Class);
    }

    public static SharedHighlighterModel FromDto(SharedHighlighterDto dto)
    {
        var list = new List<HighlighterType>(dto.OwnerTypes);
        return new SharedHighlighterModel(list);
    }

    public static ObjectOptionDto ToDto(this (string type, IEnumerable<Cell> cells) option)
    {
        return new ObjectOptionDto
        {
            Type = option.type,
            Cells = option.cells?.ToArray() ?? Array.Empty<Cell>()
        };
    }

    public static (string type, IEnumerable<Cell> cells) FromDto(this ObjectOptionDto dto)
    {
        return (dto.Type, (IEnumerable<Cell>)dto.Cells);
    }

    public static ObjectOptionDto[] ToDto(this List<(string type, IEnumerable<Cell> cells)> options)
    {
        if (options == null)
            return Array.Empty<ObjectOptionDto>();

        return options.Select(o => o.ToDto()).ToArray();
    }

    public static List<(string type, IEnumerable<Cell> cells)> FromDto(this ObjectOptionDto[] dtoArray)
    {
        if (dtoArray == null)
            return new List<(string, IEnumerable<Cell>)>();

        return dtoArray.Select(o => o.FromDto()).ToList();
    }

    public static ScoreEntryDto ToDto(this KeyValuePair<string, int> kvp)
    {
        return new ScoreEntryDto
        {
            PlayerId = kvp.Key,
            Score = kvp.Value
        };
    }

    public static ScoreEntryDto[] ToDto(this Dictionary<string, int> dict)
    {
        if (dict == null)
            return Array.Empty<ScoreEntryDto>();

        return dict.Select(kvp => kvp.ToDto()).ToArray();
    }

    public static Dictionary<string, int> FromDto(this ScoreEntryDto[] dtos)
    {
        var result = new Dictionary<string, int>();

        if (dtos == null)
            return result;

        foreach (var dto in dtos)
        {
            result[dto.PlayerId] = dto.Score;
        }

        return result;
    }

    public static PlayerScoreEntryDto ToDto(this KeyValuePair<int, (string name, int score)> kvp)
    {
        return new PlayerScoreEntryDto
        {
            Id = kvp.Key,
            Name = kvp.Value.name,
            Score = kvp.Value.score
        };
    }

    public static PlayerScoreEntryDto[] ToDto(this Dictionary<int, (string name, int score)> dict)
    {
        if (dict == null)
            return System.Array.Empty<PlayerScoreEntryDto>();

        return dict.Select(kvp => kvp.ToDto()).ToArray();
    }

    public static Dictionary<int, (string name, int score)> FromDto(this PlayerScoreEntryDto[] dtos)
    {
        var result = new Dictionary<int, (string name, int score)>();

        if (dtos == null)
            return result;

        foreach (var dto in dtos)
        {
            result[dto.Id] = (dto.Name, dto.Score);
        }

        return result;
    }

    public static NineCardLayoutDto[] ToDto(this Dictionary<Position, (int cardId, int rotation)> dict)
    {
        if (dict == null || dict.Count == 0)
            return Array.Empty<NineCardLayoutDto>();

        var result = new NineCardLayoutDto[dict.Count];
        int i = 0;
        foreach (var kvp in dict)
        {
            result[i++] = new NineCardLayoutDto
            {
                Position = kvp.Key,
                CardId = kvp.Value.cardId,
                Rotation = kvp.Value.rotation
            };
        }
        return result;
    }

    public static Dictionary<Position, (int cardId, int rotation)> FromDto(this NineCardLayoutDto[] array)
    {
        var dict = new Dictionary<Position, (int cardId, int rotation)>();
        if (array == null || array.Length == 0)
            return dict;

        foreach (var dto in array)
        {
            dict[dto.Position] = (dto.CardId, dto.Rotation);
        }
        return dict;
    }
}

[System.Serializable]
public struct ObjectOptionDto
{
    public string Type;  // id
    public Cell[] Cells;
}

[System.Serializable]
public struct SharedHighlighterDto
{
    public HighlighterType[] OwnerTypes;
    public HighlighterClass Class;
}

[System.Serializable]
public struct HighlighterDto
{
    public HighlighterType Type;
    public HighlighterClass Class;
}

[System.Serializable]
public struct ScoreEntryDto
{
    public string PlayerId;
    public int Score;
}

[System.Serializable]
public struct PlayerScoreEntryDto
{
    public int Id;
    public string Name;
    public int Score;
}


[Serializable]
public struct NineCardLayoutDto
{
    public Position Position;
    public int CardId;
    public int Rotation;
}
