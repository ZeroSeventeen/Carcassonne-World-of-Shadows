using System.Collections.Generic;

namespace GameCore
{
    public class HighlighterModel
    {
        public readonly HighlighterClass Class;
        public readonly HighlighterType Type;

        public bool IsSpecial
        {
            get => Class == HighlighterClass.Special;
        }

        public HighlighterModel(HighlighterType highlighterType, HighlighterClass highlighterClass)
        {
            Class = highlighterClass;
            Type = highlighterType;
        }

        public virtual bool HasOwner(HighlighterType ownerColor)
        {
            return Type == ownerColor;
        }
    }

    public class SharedHighlighterModel : HighlighterModel
    {
        private List<HighlighterType> _ownerTypes;
        private int _highlightedOwnerIndex = 0;

        public HighlighterType CurrentColor
        {
            get => _ownerTypes[_highlightedOwnerIndex];
        }

        public IReadOnlyList<HighlighterType> OwnerTypes
        {
            get => _ownerTypes;
        }

        public SharedHighlighterModel(List<HighlighterType> highlighterTypes) : base(highlighterTypes[0], HighlighterClass.Striped)
        {
            _ownerTypes = highlighterTypes; 
        }

        public void ChangeColor()
        {
            if (_ownerTypes == null || _ownerTypes.Count == 0)
                return;

            _highlightedOwnerIndex = (_highlightedOwnerIndex + 1) % _ownerTypes.Count;
        }

        public override bool HasOwner(HighlighterType ownerColor)
        {
            return _ownerTypes.Contains(ownerColor);
        }
    }

    public enum HighlighterType
    {
        Selection,
        Red,
        Orange,
        Yellow,
        Green,
        Lightblue,
        Blue,
        Purple,
        Suitable,
        Empty,
        All
    }

    public enum HighlighterClass
    {
        Striped,
        Full,
        Special
    }
}
