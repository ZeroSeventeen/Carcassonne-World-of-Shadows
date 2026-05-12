using System;

namespace GameCore
{
    public class Player
    {
        public virtual int MaxChips => 8;

        public event Action<int, int> OnScoreChanged;
        public event Action<int, int> OnFreeChipsNumberChanged;
        public event Action<Player> OnOccupiedObject;

        private string _name;
        protected int _score = 0;
        private ChipColor _chipColor;
        private int _id;
        private int _deviceId;
        private bool _isDemiSpectator = false;
        private Chip[] _chips;

        public int FreeChipsNumber
        {
            get
            {
                int res = 0;

                foreach (var chip in _chips)
                {
                    if (chip.IsFree)
                        res++;
                }

                return res;
            }
        }

        public bool CanEmplaceChip => FreeChipsNumber > 0;

        public string Name => _name;

        public int Score => _score;

        public ChipColor ChipColor => _chipColor;

        public int Id
        {
            get => _id;
        }

        public int DeviceId => _deviceId;

        internal bool IsDemiSpectator
        {
            get => _isDemiSpectator;
            set => _isDemiSpectator = value;
        }

        public Player(string name, ChipColor chipColor, int id, int deviceId)
        {
            _name = name;
            _chipColor = chipColor;
            _chips = new Chip[MaxChips];

            for (int i = 0; i < MaxChips; i++)
            {
                _chips[i] = new Chip(this, i);
            }
            
            _id = id;
            _deviceId = deviceId;
        }

        internal void Remove()
        {
            foreach (var chip in _chips)
                chip.Return();
        }

        public Chip EmplaceChip(LayoutObject obj)
        {
            foreach (var chip in _chips)
            {
                if (chip.IsFree)
                {
                    chip.Employ(obj);
                    LogHub.RegisterLog($"{Name} занимает {GameUtils.GetTypeNameRussian(obj.type)}");
                    OnFreeChipsNumberChanged?.Invoke(_id, FreeChipsNumber);
                    OnOccupiedObject?.Invoke(this);
                    return chip;
                }
            }

            throw new IndexOutOfRangeException("Нет свободных фишек!");
        }

        public void CheckCanReturnChip(int id)
        {
            _chips[id].CheckCanReturn();
        }

        public void GetPoints(int points, LandscapeType type)
        {
            _score += points;

            LogHub.RegisterLog($"{Name} получает {points} очков за {GameUtils.GetTypeNameRussian(type)}");
            OnScoreChanged?.Invoke(_id, _score);
            OnFreeChipsNumberChanged?.Invoke(_id, FreeChipsNumber);
        }

        public void BindChipEvents(Action<string, Cell, bool> employCallback, Action<string> returnCallback)
        {
            foreach (var chip in _chips)
            {
                chip.OnEmployed += employCallback;
                chip.OnReturned += returnCallback;
            }
        }

        internal void Restart()
        {
            _score = 0;
            _isDemiSpectator = false;

            foreach (var chip in _chips)
                chip.Restart();
        }

        internal void ClearScore()
        {
            _score = 0;
        }
    }
}
