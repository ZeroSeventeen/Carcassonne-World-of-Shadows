using System;
using System.Collections.Generic;

namespace GameCore
{
    public class HighlighterManager
    {
        private Dictionary<HighlighterType, (HighlighterModel, HighlighterModel)> _highlighters;

        public Action<IEnumerable<Position>, HighlighterModel, int> OnHighlightSmall;
        public Action<IEnumerable<Position>, HighlighterModel> OnHighlightBig;

        internal HighlighterManager()
        {
            CreateHighlighters();
        }

        internal void HighlightSmall(IEnumerable<Cell> positions, HighlighterModel highlighter, int objId)
        {
            OnHighlightSmall?.Invoke(GameUtils.CellsToPositions(positions), highlighter, objId);
        }

        internal void HighlightBig(IEnumerable<Position> positions, HighlighterModel highlighter)
        {
            OnHighlightBig?.Invoke(positions, highlighter);
        }

        private void CreateHighlighters()
        {
            _highlighters = new Dictionary<HighlighterType, (HighlighterModel, HighlighterModel)>();

            var selection = new HighlighterModel(HighlighterType.Selection, HighlighterClass.Special);
            _highlighters.Add(HighlighterType.Selection, (selection, selection));

            var suitable = new HighlighterModel(HighlighterType.Suitable, HighlighterClass.Special);
            _highlighters.Add(HighlighterType.Suitable, (suitable, suitable));

            var empty = new HighlighterModel(HighlighterType.Empty, HighlighterClass.Special);
            _highlighters.Add(HighlighterType.Empty, (empty, empty));

            // Хайлайтеры для разных игроков
            ChipColor[] colors = { ChipColor.Red, ChipColor.Orange, ChipColor.Yellow, ChipColor.Green, ChipColor.Cyan, ChipColor.Blue, ChipColor.Purple };

            foreach (var color in colors)
            {
                var type = GameUtils.ChipColorToHighlighterColor(color);
                var full = new HighlighterModel(type, HighlighterClass.Full);
                var striped = new HighlighterModel(type, HighlighterClass.Striped);
                _highlighters.Add(type, (full, striped));
            }
        }

        internal void RefreshHighlighting(LayoutObject oldObj, LayoutObject newObj)
        {
            if (oldObj != null)
            {
                HighlightSmall(oldObj.Positions, _highlighters[HighlighterType.Empty].Item1, oldObj.Id);
            }

            if (newObj == null)
                return;

            if (newObj.OwnersCount > 1)
            {
                HighlightSmall(newObj.Positions, new SharedHighlighterModel(OwnersToHighlighters(newObj.Owners)), newObj.Id);
            }
            else if (newObj.OwnersCount == 1)
                HighlightSmall(newObj.Positions, _highlighters[GameUtils.ChipColorToHighlighterColor(newObj.Owners[0].ChipColor)].Item1, newObj.Id);
            else
                HighlightSmall(newObj.Positions, _highlighters[HighlighterType.Empty].Item1, newObj.Id);
        }

        private List<HighlighterType> OwnersToHighlighters(IEnumerable<Player> owners)
        {
            var highlighters = new List<HighlighterType>();

            foreach (var player in owners)
                highlighters.Add(GameUtils.ChipColorToHighlighterColor(player.ChipColor));

            return highlighters;
        }
    }
}
