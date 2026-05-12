using System;
using System.Linq;

namespace GameCore
{
    public class Chip
    {
        private Player _owner;
        private LayoutObject _object;
        private int _id;

        public event Action<string> OnReturned;
        public event Action<string, Cell, bool> OnEmployed;

        public LayoutObject Object
        {
            get => _object;
        }

        public bool IsFree => _object == null;

        public Chip(Player owner, int id)
        {
            _owner = owner;
            _id = id;
        }

        public void ResetObject(LayoutObject newObject)
        {
            _object = newObject;

            // Переподписать этот метод на событие трансформации нового объекта
            newObject.OnTransformated += ResetObject;
            newObject.OnFinished += Return;
        }

        public void Employ(LayoutObject obj)
        {
            _object = obj;
            obj.OnFinished += Return;
            obj.OnTransformated += ResetObject;

            var lastCard = obj.OccupuedCards[obj.OccupuedCards.Count - 1];
            var positionsOnLastCard = obj.Positions.Where((Cell cell) => cell.cardX == lastCard.X && cell.cardY == lastCard.Y).ToList();
            var medianPosition = positionsOnLastCard.OrderBy(pos => pos.relativeX).ThenBy(pos => pos.relativeY).ToList()[positionsOnLastCard.Count / 2];

            OnEmployed?.Invoke(GameUtils.MakeId(_owner.Id, _id), medianPosition, obj.type == LandscapeType.Field);
        }

        public void Return()
        {
            _object = null;
            OnReturned?.Invoke(GameUtils.MakeId(_owner.Id, _id));
        }

        public void CheckCanReturn()
        {
            if (_object.IsFinished())
                _object.Finish();
        }

        internal void Restart()
        {
            _object = null;
        }
    }
}
