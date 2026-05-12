using System;
using System.Collections.Generic;

namespace GameCore
{
    internal static class GameUtils
    {
        public const int LayoutSize = 7;

        public const int PointsForFinishedCity = 2;
        public const int PointsForUnfinishedCity = 1;
        public const int PointsForRoad = 1;
        public const int PointsForField = 3;

        public static event Action OnSuitableHighlightingChanged;

        private static bool s_shouldHighlightSuitable = false;
        private static readonly Random s_rng = new Random();

        public static bool ShouldHighlightSuitable
        {
            get => s_shouldHighlightSuitable;
            set
            {
                s_shouldHighlightSuitable = value;
                OnSuitableHighlightingChanged?.Invoke();

            }
        }

        public static LandscapeType[,] ParseLandscape(string input)
        {
            char[] separators = new char[1] { ';' };
            int resultSize = 7;
            var landscape = new LandscapeType[resultSize, resultSize];
            var words = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length != resultSize * resultSize)
            {
                throw new FormatException($"Incorrect input format: {input}");
            }
            else
            {
                int counter = 0;

                for (int i = 0; i < resultSize; i++)
                {
                    for (int j = 0; j < resultSize; j++)
                    {
                        landscape[i, j] = StringToLandscape(words[counter++]);
                    }
                }
            }

            return landscape;
        }

        public static void SplitId(string id, out int playerId, out int chipId)
        {
            var parts = id.Split('-', StringSplitOptions.RemoveEmptyEntries);
            playerId = int.Parse(parts[0]);
            chipId = int.Parse(parts[1]);
        }

        public static string MakeId(int playerId, int chipId)
        {
            return $"{playerId}-{chipId}";
        }

        public static LandscapeType StringToLandscape(string input)
        {
            switch (input)
            {
                case "Field":
                case "F":
                    return LandscapeType.Field;
                case "Road":
                case "R":
                    return LandscapeType.Road;
                case "City":
                case "C":
                    return LandscapeType.City;
                case "Monastery":
                case "M":
                    return LandscapeType.Monastery;
                case "CityWall":
                case "CW":
                    return LandscapeType.CityWall;
                case "Barrier":
                case "B":
                    return LandscapeType.Barrier;
                default:
                    throw new FormatException($"Unknown landscape type: {input}");
            }
        }

       public static HighlighterType ChipColorToHighlighterColor(ChipColor color)
        {
            switch (color)
            {
                case ChipColor.Red:
                    return HighlighterType.Red;
                case ChipColor.Orange:
                    return HighlighterType.Orange;
                case ChipColor.Yellow:
                    return HighlighterType.Yellow;
                case ChipColor.Green:
                    return HighlighterType.Green;
                case ChipColor.Cyan:
                    return HighlighterType.Lightblue;
                case ChipColor.Blue:
                    return HighlighterType.Blue;
                case ChipColor.Purple:
                    return HighlighterType.Purple;
                default:
                    return HighlighterType.Empty;
            }
        }

        public static ChipColor HighlighterToChipColor(HighlighterType color)
        {
            switch (color)
            {
                case HighlighterType.Red:
                    return ChipColor.Red;
                case HighlighterType.Orange:
                    return ChipColor.Orange;
                case HighlighterType.Yellow:
                    return ChipColor.Yellow;
                case HighlighterType.Green:
                    return ChipColor.Green;
                case HighlighterType.Lightblue:
                    return ChipColor.Cyan;
                case HighlighterType.Blue:
                    return ChipColor.Blue;
                case HighlighterType.Purple:
                    return ChipColor.Purple;
                default:
                    return ChipColor.Red;
            }
        }

        public static string GetTypeNameRussian(LandscapeType type)
        {
            switch (type)
            {
                case LandscapeType.City:
                case LandscapeType.CityWall:
                    return "Город";
                case LandscapeType.Road:
                    return "Дорогу";
                case LandscapeType.Monastery:
                    return "Монастырь";
                case LandscapeType.Field:
                    return "Поле";
                default:
                    return "";
            }
        }

        public static CardsMatchingMode GetOppositeMode(CardsMatchingMode mode)
        {
            switch (mode)
            {
                case CardsMatchingMode.Top:
                    return CardsMatchingMode.Bottom;
                case CardsMatchingMode.Bottom:
                    return CardsMatchingMode.Top;
                case CardsMatchingMode.Right:
                    return CardsMatchingMode.Left;
                case CardsMatchingMode.Left:
                    return CardsMatchingMode.Right;
                default:
                    throw new ArgumentException($"Inknown mode: {mode}");
            }
        }

        public static void Shuffle<T>(this IList<T> list)
        {
            for (int i = list.Count - 1; i > 1; i--)
            {
                int j = s_rng.Next(1, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        public static Position CellToPosition(Cell cell)
        {
            int x, y;
            (x, y) = cell.AbsolutePosition;

            return new Position(x, y);
        }

        public static List<Position> CellsToPositions(IEnumerable<Cell> cells)
        {
            var positions = new List<Position>();

            foreach (var cell in cells)
                positions.Add(CellToPosition(cell));

            return positions;
        }
    }
}
