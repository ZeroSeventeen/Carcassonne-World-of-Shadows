using System.Collections.Generic;

namespace GameCore
{
    public class Card
    {
        public const int MaxId = 86;

        public readonly int id;

        private static int s_lastId = 0;

        private LandscapeType[,] _layout;
        private List<LayoutObject> _objects;
        private int _tilemapX = 0;
        private int _tilemapY = 0;

        private bool[,] _visited;

        public List<LayoutObject> Objects => _objects;

        public int X
        {
            get => _tilemapX;
        }

        public int Y
        {
            get => _tilemapY;
        }

        public float RotationAngle { get; set; }

        public Card()
        {
            id = ++s_lastId;
        }

        private Card(Card other)
        {
            id = other.id;
            _layout = other.GetLayoutCopy();
        }

        public void Prepare()
        {
            _layout = LandscapeDictionary.Instance.GetLandscapeById(id);
        }

        public LandscapeType[,] GetLayoutCopy()
        {
            return (LandscapeType[,])_layout.Clone();
        }

        public void TransposeLayout(int times)
        {
            for (int i = 0; i < times; i++)
            {
                var transposed = new LandscapeType[_layout.GetLength(0), _layout.GetLength(1)];

                for (int j = 0; j < _layout.GetLength(0); j++)
                {
                    for (int k = 0; k < _layout.GetLength(1); k++)
                    {
                        transposed[k, j] = _layout[j, k];
                    }
                }

                _layout = transposed;

                for (int j = 0; j < _layout.GetLength(0); j++)
                {
                    int left = 0;
                    int right = _layout.GetLength(0) - 1;
                    while (left < right)
                    {
                        var temp = _layout[j, left];
                        _layout[j, left] = _layout[j, right];
                        _layout[j, right] = temp;

                        left++;
                        right--;
                    }
                }
            }
        }

        public void SetTilemapPosition(int x, int y)
        {
            _tilemapX = x;
            _tilemapY = y;
        }

        internal static void ClearLastId()
        {
            s_lastId = 0;
        }

        /// <summary>
        /// Проверка возможности стыковки данной карточки с другой выбранной стороной
        /// </summary>
        /// <param name="another">Карточка для стыковки</param>
        /// <param name="mode">Сторона данной карточки, по которой проходит стыковка</param>
        /// <returns></returns>
        public bool MatchesWith(Card another, CardsMatchingMode mode)
        {
            var sliceThis = GetLayoutSlice(mode);
            var sliceAnother = another.GetLayoutSlice(GameUtils.GetOppositeMode(mode));

            for (int i = 0; i < GameUtils.LayoutSize; i++)
            {
                if (!CheckLandscapeTypeMatching(sliceThis[i], sliceAnother[i]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Возвращает "срез" разметки объектов с соответствующей стороны
        /// </summary>
        /// <param name="mode">С какой стороны карточки нужен срез</param>
        /// <returns></returns>
        public LandscapeType[] GetLayoutSlice(CardsMatchingMode mode)
        {
            var result = new List<LandscapeType>();

            switch (mode)
            {
                case CardsMatchingMode.Right:
                    for (int i = 0; i < GameUtils.LayoutSize; i++)
                    {
                        result.Add(_layout[i, GameUtils.LayoutSize - 1]);
                    }
                    break;
                case CardsMatchingMode.Left:
                    for (int i = 0; i < GameUtils.LayoutSize; i++)
                    {
                        result.Add(_layout[i, 0]);
                    }
                    break;
                case CardsMatchingMode.Top:
                    for (int i = 0; i < GameUtils.LayoutSize; i++)
                    {
                        result.Add(_layout[0, i]);
                    }
                    break;
                case CardsMatchingMode.Bottom:
                    for (int i = 0; i < GameUtils.LayoutSize; i++)
                    {
                        result.Add(_layout[GameUtils.LayoutSize - 1, i]);
                    }
                    break;
            }

            return result.ToArray();
        }

        /// <summary>
        /// Проверка допустимости стыковки между двумя типами объектов
        /// </summary>
        /// <param name="first">Первый тип</param>
        /// <param name="second">Второй тип</param>
        /// <returns></returns>
        private static bool CheckLandscapeTypeMatching(LandscapeType first, LandscapeType second)
        {
            if (first == LandscapeType.Barrier || second == LandscapeType.Barrier)
                return true;

            if (first == LandscapeType.CityWall)
            {
                if (second == LandscapeType.CityWall || second == LandscapeType.City || second == LandscapeType.Field)
                    return true;
                else
                    return false;
            }
            else if (second == LandscapeType.CityWall)
            {
                if (first == LandscapeType.City || first == LandscapeType.Field || first == LandscapeType.CityWall)
                    return true;
                else
                    return false;
            }
            else
            {
                if (first == second)
                    return true;
                else
                    return false;
            }
        }

        private LayoutObject DetectObject(int startX, int startY)
        {
            LandscapeType targetType = _layout[startY, startX];

            if (targetType == LandscapeType.Barrier)
            {
                _visited[startY, startX] = true;
                return new LayoutObject(targetType);
            }

            if (targetType == LandscapeType.CityWall)
                targetType = LandscapeType.City;

            var obj = new LayoutObject(targetType);

            // Стек для DFS
            var stack = new Stack<Cell>();
            stack.Push(new Cell(startX, startY, _tilemapX, _tilemapY));
            _visited[startY, startX] = true;

            // Сдвиги по четырём направлениям (вверх, вниз, влево, вправо)
            int[] dx = { 1, -1, 0, 0 };
            int[] dy = { 0, 0, 1, -1 };

            while (stack.Count > 0)
            {
                Cell p = stack.Pop();
                obj.AddPosition(p);

                for (int i = 0; i < 4; i++)
                {
                    int nx = p.relativeX + dx[i];
                    int ny = p.relativeY + dy[i];

                    if (IsInside(nx, ny) &&
                        !_visited[ny, nx] &&
                        AreTheSameObject(_layout[ny, nx], targetType))
                    {
                        _visited[ny, nx] = true;
                        stack.Push(new Cell(nx, ny, _tilemapX, _tilemapY));
                    }
                }
            }

            obj.RegisterOccupiedCard(this);
            return obj;
        }

        public List<LayoutObject> FindObjects()
        {
            _visited = new bool[GameUtils.LayoutSize, GameUtils.LayoutSize];
            var result = new List<LayoutObject>();

            for (int y = 0; y < GameUtils.LayoutSize; y++)
            {
                for (int x = 0; x < GameUtils.LayoutSize; x++)
                {
                    if (!_visited[y, x])
                    {
                        var obj = DetectObject(x, y);
                        if (!obj.IsEmpty)
                            result.Add(obj);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Проверка принадлежности позиции (x, y) стандартной матрице 7x7 - матрице разметки карточки
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private bool IsInside(int x, int y)
        {
            return x >= 0 && x < GameUtils.LayoutSize &&
                   y >= 0 && y < GameUtils.LayoutSize;
        }

        private bool AreTheSameObject(LandscapeType first, LandscapeType second)
        {
            if (first == LandscapeType.CityWall)
            {
                if (second == LandscapeType.CityWall || second == LandscapeType.City)
                    return true;
                else
                    return false;
            }
            else if (second == LandscapeType.CityWall)
            {
                if (first == LandscapeType.City || first == LandscapeType.CityWall)
                    return true;
                else
                    return false;
            }
            else
            {
                return first == second;
            }
        }

        public List<LayoutObject> GetFreeObjects()
        {
            var result = new List<LayoutObject>();

            foreach (var obj in _objects)
            {
                if (obj.IsFree)
                    result.Add(obj);
            }

            return result;
        }

        public void RewriteObjects(List<LayoutObject> objects)
        {
            _objects = objects;
        }

        /// <summary>
        /// Получение копии данной карточки для проверки возможности размещения на поле
        /// </summary>
        /// <returns>Копия данной карточки с таким же id и layout</returns>
        public Card GetMockCopy()
        {
            return new Card(this);
        }

        public static void Restart()
        {
            s_lastId = 0;
        }
    }
}
