

namespace Artemida
{
    internal class MissionOptions
    {
        private string name = "";
        public required string StationName 
        { 
            get => name;
            init
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название станции не может быть пустым");
                name = value;
            }
        }
        private int _crewCount;
        public int CrewCount 
        { 
            get => _crewCount;
            init
            {
                if (value < 1 || value > 10)
                    throw new ArgumentOutOfRangeException(nameof(CrewCount), 
                        "Экипаж может быть от 1 до 10 человек");
                _crewCount = value;
            } 
        }
        private int _days;
        public int Days 
        { 
            get => _days;
            init
            {
                if (value < 1 || value > 30)
                    throw new ArgumentOutOfRangeException(nameof(Days),
                        "Диапозон дней может быть от 1 до 30");
                _days = value;
            } 
        }
        public bool DustStormOnDayThree { get; init; }
    }
}
