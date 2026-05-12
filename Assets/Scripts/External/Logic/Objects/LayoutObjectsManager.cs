using System;
using System.Collections.Generic;
using System.Linq;

namespace GameCore
{
    public class LayoutObjectsManager
    {
        private List<LayoutObject> _objects;

        public LayoutObjectsManager()
        {
            _objects = new List<LayoutObject>();
        }

        public void RemoveObjects(params LayoutObject[] objects)
        {
            foreach (var obj in objects)
                _objects.Remove(obj);
        }

        public void AddObjects(params LayoutObject[] objects)
        {
            foreach (var obj in objects)
                _objects.Add(obj);
        }

        public void FinishFields()
        {
            int pointsCounter;

            foreach (var obj in _objects)
            {
                if (obj.type != LandscapeType.Field)
                    continue;

                pointsCounter = 0;

                foreach (var obj2 in _objects)
                {
                    if (obj2.type == LandscapeType.City && obj2.Finished && AreNeighbours(obj, obj2))
                        pointsCounter += GameUtils.PointsForField;
                }

                obj.Finish(pointsCounter);
            }
        }

        public void FinishAll()
        {
            FinishFields();

            foreach (var obj in _objects)
            {
                if (obj.type == LandscapeType.Field)
                    continue;
                else
                    obj.Finish(true);
            }
        }

        private bool AreNeighbours(LayoutObject first, LayoutObject second)
        {
            // Объекты соприкасаются, если:
            // Необходимое условие: они располагаются на одной карточке
            // Достаточное условие: у них есть буквально соседние клеточки-позиции

            foreach (var card in first.OccupuedCards)
            {
                if (second.OccupiesCardOnPosition(card.X, card.Y))
                {
                    foreach (var pos in first.Positions)
                    {
                        foreach (var pos2 in second.Positions)
                        {
                            int x1, y1, x2, y2;
                            (x1, y1) = pos.AbsolutePosition;
                            (x2, y2) = pos2.AbsolutePosition;
                            int diff = Math.Abs(x1 - x2) + Math.Abs(y1 - y2);

                            if (diff <= 1)
                                return true;
                        }
                    }
                }
            }

            return false;
        }

        public LayoutObject FindObject(string type, List<Cell> positions)
        {
            foreach (var obj in _objects)
            {
                if (!obj.IsFinished())
                {
                    foreach (var pos in positions)
                    {
                        if (obj.Positions.Contains(pos))
                            return obj;
                    }
                }
            }

            return null;
        }

        public void Restart()
        {
            _objects.Clear();
        }

        internal void RemoveOwner(Player player)
        {
            foreach (var obj in _objects)
            {
                obj.RemoveOwner(player);
            }
        }

        internal void OccupyAll(Player p)
        {
            p.ClearScore();

            foreach (var obj in _objects)
            {
                if (obj.type == LandscapeType.Field)
                    continue;

                if (obj.Finished)
                    p.GetPoints(obj.CountPointsInGame(), obj.type);
                else
                    p.GetPoints(obj.CountPointsInTheEnd(), obj.type);
            }

            foreach (var obj in _objects)
            {
                if (obj.type == LandscapeType.Field)
                {
                    int pointsCounter = 0;

                    foreach (var obj2 in _objects)
                    {
                        if (obj2.type == LandscapeType.City && obj2.Finished && AreNeighbours(obj, obj2))
                            pointsCounter += GameUtils.PointsForField;
                    }

                    p.GetPoints(pointsCounter, LandscapeType.Field);
                }
            }
        }
    }
}
