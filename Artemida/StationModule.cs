

namespace Artemida
{
    internal abstract class StationModule : IComparable<StationModule>
    {
        private string _name = "";

        public string Name 
        { 
            get => _name;
            init
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название не может быть пустым");
                _name = value;
            }
        }

        public StationModule(string name)
        {
            Name = name;
        }

        public bool IsOnline { get; private set; }
        public abstract string Kind { get; }

        public virtual int EnergyUse => 0;

        public void TurnOn()
        {
            if (IsOnline)
                throw new InvalidOperationException("Модуль уже включен");

            IsOnline = true;
        }

        public void TurnOff()
        {
            if (!IsOnline)
                throw new InvalidOperationException("Модуль уже выключен");

            IsOnline = false;
        }

        public int CompareTo(StationModule? other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other));

            return string.Compare(Name, other.Name, StringComparison.Ordinal);
        }

        public virtual void RunDay()
        {
        }

        public override string ToString() => $@"Название: {Name}
Тип: {Kind}
Статус: {(IsOnline ? "Включен" : "Выключен")}";
    }
}
